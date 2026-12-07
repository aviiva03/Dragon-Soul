using System.Collections;
using UnityEngine;

public class BiyuDebuff : MonoBehaviour {
    private Health _enemyHealth;
    private float _damagePerTick;
    private float _duration;
    private float _tickInterval = 1f;

    public void Setup(float duration, float damagePercentPerTick) {
        _enemyHealth = GetComponent<Health>();
        if (_enemyHealth == null) return;

        _duration = duration;
        _damagePerTick = _enemyHealth.Max * (damagePercentPerTick / 100f);

        StopAllCoroutines();
        StartCoroutine(DebuffRoutine());
    }

    private IEnumerator DebuffRoutine() {
        float timer = 0f;

        while (timer < _duration) {
            yield return new WaitForSeconds(_tickInterval);

            if (_enemyHealth == null || !_enemyHealth.IsAlive) {
                Destroy(this);
                yield break;
            }

            int damage = Mathf.RoundToInt(_damagePerTick);
            _enemyHealth.TakeDamage(damage, transform.position);

            timer += _tickInterval;
        }

        Destroy(this);
    }
}