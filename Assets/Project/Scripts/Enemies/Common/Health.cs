using System;
using UnityEngine;

public class Health : MonoBehaviour, IDamageable {

    [SerializeField] private int _maxHealth = 100;
    private int _currentHealth;
    private PlayerController _player;

    public event Action<int, int> OnHealthChanged;
    public event Action OnDied;
    public event Action<int, Vector3> OnDamaged; // Для эффектов попадания

    public bool IsAlive => _currentHealth > 0;
    public int Current => _currentHealth;
    public int Max => _maxHealth;

    private void Awake() {
        TryGetComponent(out _player);
        _currentHealth = _maxHealth;
    }

    private void Start() {
        OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
    }

    public void TakeDamage(int amount, Vector3 hitPoint) {
        if (!IsAlive) return;
        if (amount <= 0) return;
        if (_player != null && _player.IsInvulnerable) return;

        if (_player != null && RubyJourney.HasNeedle) amount = Mathf.Max(1, Mathf.RoundToInt(amount * 0.8f));
        _currentHealth = Mathf.Max(0, _currentHealth - amount);
        OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
        OnDamaged?.Invoke(amount, hitPoint);

        if (!IsAlive) {
            OnDied?.Invoke();
        }
    }

    public void Heal(int amount) {
        if (!IsAlive || amount <= 0) return;

        _currentHealth = Mathf.Min(_maxHealth, _currentHealth + amount);
        OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
    }

    public void Revive() {
        _currentHealth = _maxHealth;
        OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
    }
}