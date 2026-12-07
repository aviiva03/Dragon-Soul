using UnityEngine;
using UnityEngine.UI;

public abstract class HealthBarBase : MonoBehaviour {

    [Header("Base")]
    [SerializeField] protected Health _health;
    [SerializeField] protected Image _fillImage;

    protected virtual void Start() {
        if (_health == null) {
            Debug.LogError($"[{GetType().Name}] Health не назначен на {name}!", this);
            return;
        }

        _health.OnHealthChanged += UpdateBar;
        _health.OnDied += HandleDeath;

        UpdateBar(_health.Current, _health.Max);
    }

    protected virtual void OnDestroy() {
        if (_health != null) {
            _health.OnHealthChanged -= UpdateBar;
            _health.OnDied -= HandleDeath;
        }
    }

    protected virtual void UpdateBar(int current, int max) {
        if (_fillImage != null)
            _fillImage.fillAmount = max > 0 ? (float)current / max : 0f;
    }

    protected virtual void HandleDeath() { }
}