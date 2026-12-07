using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StoryManager : MonoBehaviour {
    public static StoryManager Instance { get; private set; }

    [Header("Stealth Guards To Remove")]
    [SerializeField] private GameObject[] _stealthGuardsToRemove;

    [Header("Stage 1: Small Enemies")]
    [SerializeField] private GameObject[] _smallEnemies;

    [Header("Wall Destruction")]
    [SerializeField] private GameObject _wallParent;

    [Header("Stage 2: Bosses")]
    [SerializeField] private GameObject[] _bosses;
    [SerializeField] private string[] _bossIDs;

    [Header("Bridge Trigger")]
    [Tooltip("Триггер перехода на следующий остров (активируется только после победы над боссами)")]
    [SerializeField] private GameObject _bridgeTrigger;

    private int _enemiesAlive = 0;
    private int _bossesAlive = 0;

    private void Awake() {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;
    }

    private void Start() {
        if (PlayerProgress.Instance == null) return;

        // Если арена полностью пройдена
        if (PlayerProgress.Instance.IsArenaCleared) {
            if (_wallParent != null) _wallParent.SetActive(false);
            if (_bridgeTrigger != null) _bridgeTrigger.SetActive(true);
            DisableAllEnemies(); // На всякий случай
            return;
        }

        // Если первая волна пройдена, но боссы еще нет (например, вышли из игры во время боя с боссами)
        if (PlayerProgress.Instance.IsStage1Cleared) {
            if (_wallParent != null) _wallParent.SetActive(false);
            if (_bridgeTrigger != null) _bridgeTrigger.SetActive(false);
            SpawnBosses(); // Спавним сразу боссов
            return;
        }

        // Иначе — стена на месте, триггер выключен
        if (_wallParent != null) _wallParent.SetActive(true);
        if (_bridgeTrigger != null) _bridgeTrigger.SetActive(false);
    }

    private void DisableAllEnemies() {
        if (_smallEnemies != null) foreach (var e in _smallEnemies) if (e != null) e.SetActive(false);
        if (_bosses != null) foreach (var b in _bosses) if (b != null) b.SetActive(false);
    }

    // --- СТАРТ АРЕНЫ (вызывается из StoryTrigger) ---

    public void StartStage1() {
        if (PlayerProgress.Instance != null && PlayerProgress.Instance.IsArenaCleared) return;
        if (PlayerProgress.Instance != null && PlayerProgress.Instance.IsStage1Cleared) return;

        ClearStealthArea();

        _enemiesAlive = 0;
        foreach (var enemy in _smallEnemies) {
            if (enemy != null) {
                enemy.SetActive(true);
                _enemiesAlive++;
                var health = enemy.GetComponent<Health>();
                if (health != null) {
                    health.Revive();
                    health.OnDied -= OnEnemyDied; // Защита от дублей
                    health.OnDied += OnEnemyDied;
                }
            }
        }
    }

    private void OnEnemyDied() {
        _enemiesAlive--;
        if (_enemiesAlive <= 0) {
            StartCoroutine(BreakWallRoutine());
        }
    }

    private IEnumerator BreakWallRoutine() {
        if (_wallParent != null) _wallParent.SetActive(false);

        // СОХРАНЯЕМ, что первая волна пройдена!
        if (PlayerProgress.Instance != null) PlayerProgress.Instance.SetStage1Cleared();

        yield return new WaitForSeconds(1f);
        SpawnBosses();
    }

    // --- СПАВН БОССОВ ---

    public void SpawnBosses() {
        _bossesAlive = 0;

        if (BossHealthBarManager.Instance != null) {
            BossHealthBarManager.Instance.ClearAllBars();
        }

        for (int i = 0; i < _bosses.Length; i++) {
            GameObject boss = _bosses[i];
            string bossID = (i < _bossIDs.Length) ? _bossIDs[i] : boss.name;

            if (boss != null) {
                boss.SetActive(true);
                _bossesAlive++;

                var health = boss.GetComponent<Health>();
                if (health != null) {
                    health.Revive();

                    health.OnDied -= () => OnBossDied(bossID); // Защита
                    health.OnDied += () => OnBossDied(bossID);

                    if (BossHealthBarManager.Instance != null) {
                        BossHealthBarManager.Instance.RegisterBoss(health, boss.name);
                    }
                }

                var bossController = boss.GetComponent<BossController>();
                if (bossController != null) bossController.ForceCombat();
            }
        }
    }

    private void OnBossDied(string bossID) {
        _bossesAlive--;
        if (PlayerProgress.Instance != null) PlayerProgress.Instance.RegisterBossDefeated(bossID);

        if (_bossesAlive <= 0) {
            if (PlayerProgress.Instance != null) PlayerProgress.Instance.SetArenaCleared();

            if (_wallParent != null) _wallParent.SetActive(false);

            // АКТИВИРУЕМ МОСТ!
            if (_bridgeTrigger != null) _bridgeTrigger.SetActive(true);
        }
    }

    // --- РЕСПАВН (вызывается из GameManager при смерти игрока) ---

    public void RespawnBossesOnly() {
        if (PlayerProgress.Instance == null || PlayerProgress.Instance.IsArenaCleared) return;

        // Если стена уже скрыта (значит, первая волна пройдена) — спавним БОССОВ
        if (_wallParent == null || !_wallParent.activeSelf) {
            SpawnBosses();
        }
        // Иначе — спавним МЕЛКИХ ВРАГОВ
        else {
            _enemiesAlive = 0;
            foreach (var enemy in _smallEnemies) {
                if (enemy != null) {
                    enemy.SetActive(true);
                    _enemiesAlive++;
                    var health = enemy.GetComponent<Health>();
                    if (health != null) {
                        health.Revive();
                        health.OnDied -= OnEnemyDied;
                        health.OnDied += OnEnemyDied;
                    }
                }
            }
        }
    }

    private void ClearStealthArea() {
        if (_stealthGuardsToRemove != null) {
            foreach (var guard in _stealthGuardsToRemove) {
                if (guard != null) {
                    var stateObj = guard.GetComponent<WorldStateObject>();
                    if (stateObj != null) stateObj.DestroyAndSave();
                    else Destroy(guard);
                }
            }
        }
    }
}