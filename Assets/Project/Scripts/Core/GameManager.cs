using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour {
    public static GameManager Instance { get; private set; }

    [Header("Player")]
    [SerializeField] private Transform _player;

    [Header("Respawn Settings")]
    [SerializeField] private Transform _defaultRespawnPoint;
    [SerializeField] private GameTextsData _textsData;

    [Header("Island Settings")]
    [Tooltip("�����, ���� ����� ��������������� ��� �������� �� ����� ������")]
    [SerializeField] private Transform _islandArrivalPoint;
    [Tooltip("��� ������ ����� ���� (����� �� ��������������� ��� ������)")]
    [SerializeField] private string _firstSceneName = "Temple";

    private Transform _currentRespawnPoint;

    public Transform Player => _player;
    private bool _started;
    public void BindTraveller(Transform hero) {
        if (!hero || _player == hero) return;
        if (_started && _player && _player.TryGetComponent<Health>(out var prior)) prior.OnDied -= HandlePlayerDeath;
        _player = hero;
        if (_started && _player.TryGetComponent<Health>(out var current)) current.OnDied += HandlePlayerDeath;
    }

    public event Action OnPlayerDetected;
    public event Action OnPlayerRespawn;

    private void Awake() {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        _currentRespawnPoint = _defaultRespawnPoint;
    }

    private void Start() {
        _started = true;
        if (_player != null) {
            var health = _player.GetComponent<Health>();
            if (health != null) health.OnDied += HandlePlayerDeath;
        }

        if (PlayerProgress.Instance != null) {
            if (SceneManager.GetActiveScene().name != _firstSceneName && _islandArrivalPoint != null) {
                TeleportUtils.Teleport(_player, _islandArrivalPoint.position, _islandArrivalPoint.rotation);
                PlayerProgress.Instance.SetPlayerPosition(_islandArrivalPoint.position, _islandArrivalPoint.rotation);
                return;
            }

            if (PlayerProgress.Instance.TryGetPlayerPosition(out Vector3 pos, out Quaternion rot)) {
                TeleportUtils.Teleport(_player, pos, rot);
            } else if (_defaultRespawnPoint != null) {
                TeleportUtils.Teleport(_player, _defaultRespawnPoint.position, _defaultRespawnPoint.rotation);
            }
        }
    }

    private void OnDestroy() {
        if (_player != null) {
            var health = _player.GetComponent<Health>();
            if (health != null) health.OnDied -= HandlePlayerDeath;
        }
    }

    private void HandlePlayerDeath() {
        string text = _textsData != null ? _textsData.DeathText : "�� �������";
        RespawnPlayer(text);
    }

    public void SetRespawnPoint(Transform newPoint) {
        if (newPoint != null) _currentRespawnPoint = newPoint;
    }

    public void RespawnFromFall() {
        string text = _textsData != null ? _textsData.FallText : "������� � ������";
        RespawnPlayer(text);
    }

    public void RespawnFromStealth() {
        string text = _textsData != null ? _textsData.DetectedText : "��� ��������!";
        RespawnPlayer(text);
    }

    public void RespawnPlayer(string fadeText = null) {
        if (_player == null || _currentRespawnPoint == null) return;

        OnPlayerDetected?.Invoke();

        if (fadeText == null) {
            fadeText = _textsData != null ? _textsData.DefaultRespawnText : "�����������...";
        }

        var movement = _player.GetComponent<PlayerController>();
        var animator = _player.GetComponent<PlayerAnimator>();
        if (movement != null) movement.enabled = false;
        if (animator != null) animator.enabled = false;

        if (ScreenFaderUI.Instance != null) {
            ScreenFaderUI.Instance.PlayFade(fadeText, () => TeleportAndRevive(_currentRespawnPoint.position, _currentRespawnPoint.rotation));
        } else {
            TeleportAndRevive(_currentRespawnPoint.position, _currentRespawnPoint.rotation);
        }
    }

    private void TeleportAndRevive(Vector3 position, Quaternion rotation) {
        TeleportUtils.Teleport(_player, position, rotation);

        var health = _player.GetComponent<Health>();
        if (health != null) health.Revive();

        FallZone[] allFallZones = FindObjectsOfType<FallZone>();
        foreach (var zone in allFallZones) {
            zone.ResetZone();
        }

        if (StoryManager.Instance != null) {
            StoryManager.Instance.RespawnBossesOnly();
        }

        var movement = _player.GetComponent<PlayerController>();
        var animator = _player.GetComponent<PlayerAnimator>();
        if (movement != null) movement.enabled = true;
        if (animator != null) animator.enabled = true;

        OnPlayerRespawn?.Invoke();
    }

    public void SavePlayerLocation() {
        if (_player == null || PlayerProgress.Instance == null) return;

        PlayerProgress.Instance.SetPlayerPosition(_player.position, _player.rotation);
        SaveSystem.SaveGame();
    }
}