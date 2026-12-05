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
    [SerializeField] private Transform _islandArrivalPoint;

    private Transform _currentRespawnPoint;

    public Transform Player => _player;

    public event Action OnPlayerDetected;
    public event Action OnPlayerRespawn;

    private void Awake() {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        _currentRespawnPoint = _defaultRespawnPoint;
    }

    private void Start() {
        if (_player != null) {
            var health = _player.GetComponent<Health>();
            if (health != null) health.OnDied += HandlePlayerDeath;
        }

        if (PlayerProgress.Instance != null) {
            // Если это НЕ первый остров (Рубиновый), и игрок только что приплыл, 
            // ставим его на точку прибытия.
            if (SceneManager.GetActiveScene().name != "Temple") // Имя твоей первой сцены
            {
                if (_islandArrivalPoint != null) {
                    TeleportPlayer(_islandArrivalPoint.position, _islandArrivalPoint.rotation);
                    // Сохраняем эту точку как чекпоинт
                    PlayerProgress.Instance.SetPlayerPosition(_islandArrivalPoint.position, _islandArrivalPoint.rotation);
                    return;
                }
            }

            // Если есть сейв — ставим на сохраненную позицию
            if (PlayerProgress.Instance.TryGetPlayerPosition(out Vector3 pos, out Quaternion rot)) {
                TeleportPlayer(pos, rot);
            } else {
                TeleportPlayer(_defaultRespawnPoint.position, _defaultRespawnPoint.rotation);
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
        string text = _textsData != null ? _textsData.DeathText : "ВЫ ПОГИБЛИ";
        RespawnPlayer(text);
    }

    public void SetRespawnPoint(Transform newPoint) {
        if (newPoint != null) _currentRespawnPoint = newPoint;
    }

    public void RespawnFromFall() {
        string text = _textsData != null ? _textsData.FallText : "ПАДЕНИЕ В БЕЗДНУ";
        RespawnPlayer(text);
    }

    public void RespawnFromStealth() {
        string text = _textsData != null ? _textsData.DetectedText : "ВАС ЗАМЕТИЛИ!";
        RespawnPlayer(text);
    }

    public void RespawnPlayer(string fadeText = null) {
        if (_player == null || _currentRespawnPoint == null) return;

        OnPlayerDetected?.Invoke();

        if (fadeText == null) {
            fadeText = _textsData != null ? _textsData.DefaultRespawnText : "ВОЗВРАЩЕНИЕ...";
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
        TeleportPlayer(position, rotation);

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

    private void TeleportPlayer(Vector3 position, Quaternion rotation) {
        var cc = _player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        _player.position = position;
        _player.rotation = rotation;

        if (cc != null) cc.enabled = true;
    }

    public void SavePlayerLocation() {
        if (_player == null || PlayerProgress.Instance == null) return;

        PlayerProgress.Instance.SetPlayerPosition(_player.position, _player.rotation);
        SaveSystem.SaveGame();
    }
}