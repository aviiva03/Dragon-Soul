using UnityEngine;

public class EnemyAttackState : State {

    private readonly EnemyController _enemy;
    private readonly AttackExecutor _executor;

    private ComboData _currentCombo;
    private int _stepIndex;

    private bool _isRecovering = false;
    private float _recoveryTimer = 0f;
    private const float RecoveryDuration = 0.8f;

    private AttackData CurrentStep => _currentCombo.steps[_stepIndex];

    public EnemyAttackState(EnemyController enemy) {
        _enemy = enemy;
        _executor = new AttackExecutor(enemy);

        _executor.OnHitMoment += HandleHitMoment;
        _executor.OnFinished += HandleFinished;
    }

    public override void Enter() {
        _enemy.Animator.SetBool("isIdle", false);
        _enemy.Animator.SetBool("isWalking", false);
        _enemy.Animator.SetBool("isRunning", false);

        _enemy.StopMoving();
        _enemy.Agent.updateRotation = false;
        _isRecovering = false;
        _recoveryTimer = 0f;

        if (_enemy.PendingCombo != null) {
            _currentCombo = _enemy.PendingCombo;
            _enemy.ClearPendingCombo();
        } else {
            _currentCombo = _enemy.SimpleAttackSelector.SelectCombo(_enemy.DistanceToPlayer());
        }

        if (_currentCombo == null) {
            _enemy.ToChase();
            return;
        }

        _stepIndex = 0;
        _executor.Start(CurrentStep);
    }

    public override void Update() {
        if (_isRecovering) {
            _recoveryTimer += Time.deltaTime;
            if (_recoveryTimer >= RecoveryDuration) {
                _isRecovering = false;
                ReturnToChaseOrIdle();
            }
            return;
        }
        _executor.Tick();
    }

    public override void Exit() {
        _enemy.Agent.updateRotation = true;
    }

    private void HandleHitMoment() {
        if (!CombatUtils.IsPlayerInAttackZone(_enemy.transform, _enemy.Player, CurrentStep)) return;

        if (_enemy.Player.TryGetComponent(out IDamageable target))
            target.TakeDamage(CurrentStep.damage, _enemy.Player.position);
    }

    private void HandleFinished() {
        _stepIndex++;

        if (_stepIndex >= _currentCombo.steps.Length) {
            _enemy.NotifyAttackFinished();
            _isRecovering = true;
            _recoveryTimer = 0f;
        } else {
            _executor.Start(CurrentStep);
        }
    }

    private void ReturnToChaseOrIdle() {
        if (_enemy.DistanceToPlayer() <= _enemy.DetectionRange && _enemy.CanSeePlayer())
            _enemy.ToChase();
        else
            _enemy.ToIdle();
    }
}