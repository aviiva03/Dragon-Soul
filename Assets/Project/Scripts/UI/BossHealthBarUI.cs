using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BossHealthBarUI : HealthBarBase {

    [Header("Boss UI")]
    [SerializeField] private TMP_Text _bossNameText;
    [SerializeField] private CanvasGroup _canvasGroup;

    [Header("Settings")]
    [SerializeField] private float _fadeDuration = 0.3f;
    [SerializeField] private float _showDistance = 15f;

    private Transform _bossTransform;
    private Transform _playerTransform;
    private bool _isVisible = false;
    private Coroutine _fadeRoutine;

    protected override void Start() { }

    public void Setup(Health health, string bossName, Transform bossTransform, Transform playerTransform) {
        _health = health;
        _bossNameText.text = bossName;
        _bossTransform = bossTransform;
        _playerTransform = playerTransform;

        _health.OnHealthChanged += UpdateBar;
        _health.OnDied += HandleDeath;

        UpdateBar(_health.Current, _health.Max);

        _canvasGroup.alpha = 0f;
        _isVisible = false;
    }

    private void Update() {
        if (_bossTransform == null || _playerTransform == null) return;

        float distance = Vector3.Distance(_playerTransform.position, _bossTransform.position);
        SetVisibility(distance <= _showDistance);
    }

    public void SetVisibility(bool visible) {
        if (_isVisible == visible) return;
        _isVisible = visible;

        if (_fadeRoutine != null) StopCoroutine(_fadeRoutine);
        _fadeRoutine = UIFader.PlayFade(this, _canvasGroup,
            _canvasGroup.alpha, visible ? 1f : 0f, _fadeDuration);
    }

    protected override void HandleDeath() {
        SetVisibility(false);
        Destroy(gameObject, 1.5f);
    }
}