using System.Collections;
using UnityEngine;

public class CrumblingPlatform : MonoBehaviour {

    [Header("Settings")]
    [Tooltip("Через сколько секунд после наступания платформа начнет падать")]
    [SerializeField] private float _crumbleDelay = 1.5f;

    [Tooltip("Через сколько секунд платформа восстановится после падения")]
    [SerializeField] private float _respawnTime = 4f;

    [Header("Detection")]
    [Tooltip("Радиус проверки от groundCheck игрока")]
    [SerializeField] private float _checkRadius = 0.3f;

    [Header("Fall Respawn")]
    [Tooltip("Точка, куда телепортируется игрок при падении. Если пусто — телепорт на стартовую позицию игрока.")]
    [SerializeField] private Transform _customRespawnPoint;

    [Header("Effects (Optional)")]
    [Tooltip("Объект, который визуально трясется (если пусто — берется этот же объект)")]
    [SerializeField] private Transform _visualTransform;
    [SerializeField] private float _shakeIntensity = 0.05f;

    private Collider _collider;
    private MeshRenderer _meshRenderer;
    private Vector3 _originalPosition;
    private bool _isTriggered = false;

    private Transform _playerGroundCheck;
    private Transform _playerTransform;
    private bool _isPlayerFalling = false;

    private Vector3 _playerStartPos;
    private Quaternion _playerStartRot;

    private void Awake() {
        _collider = GetComponent<Collider>();
        _meshRenderer = GetComponent<MeshRenderer>();

        if (_visualTransform == null) _visualTransform = transform;
        _originalPosition = _visualTransform.localPosition;
    }

    private void Start() {
        // Ищем игрока и его GroundCheck
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) {
            _playerTransform = player.transform;
            _playerStartPos = player.transform.position;
            _playerStartRot = player.transform.rotation;

            // Ищем дочерний объект с именем GroundCheck (проверь, как он у тебя называется!)
            _playerGroundCheck = player.transform.Find("GroundCheck");
        }
    }

    private void Update() {
        // 1. Проверка: стоит ли игрок на платформе
        if (!_isTriggered && _playerGroundCheck != null) {
            if (Physics.CheckSphere(_playerGroundCheck.position, _checkRadius)) {
                RaycastHit hit;
                if (Physics.Raycast(_playerGroundCheck.position + Vector3.up * 0.1f, Vector3.down, out hit, _checkRadius + 0.2f)) {
                    if (hit.collider == _collider) {
                        _isTriggered = true;
                        _isPlayerFalling = true;
                        StartCoroutine(CrumbleRoutine());
                    }
                }
            }
        }

        // 2. Проверка: если игрок упал ниже платформы на 2 метра — телепортируем
        if (_isPlayerFalling && _playerTransform != null) {
            if (_playerTransform.position.y < transform.position.y - 2f) {
                _isPlayerFalling = false;
                TeleportPlayer();
            }
        }
    }

    private IEnumerator CrumbleRoutine() {
        // 1. Тряска
        float timer = 0f;
        while (timer < _crumbleDelay) {
            timer += Time.deltaTime;

            float offsetX = (Random.value - 0.5f) * _shakeIntensity;
            float offsetZ = (Random.value - 0.5f) * _shakeIntensity;
            _visualTransform.localPosition = _originalPosition + new Vector3(offsetX, 0f, offsetZ);

            yield return null;
        }

        // 2. Падение (исчезновение)
        _collider.enabled = false;
        _meshRenderer.enabled = false;
        _visualTransform.localPosition = _originalPosition;

        // 3. Ожидание восстановления
        yield return new WaitForSeconds(_respawnTime);

        // 4. Восстановление
        _collider.enabled = true;
        _meshRenderer.enabled = true;
        _isTriggered = false;
    }

    private void TeleportPlayer() {
        if (_playerTransform == null) return;

        Vector3 targetPos = _customRespawnPoint != null ? _customRespawnPoint.position : _playerStartPos;
        Quaternion targetRot = _customRespawnPoint != null ? _customRespawnPoint.rotation : _playerStartRot;

        // Используем TeleportUtils, который корректно отключает CharacterController
        TeleportUtils.Teleport(_playerTransform, targetPos, targetRot);

        // Сбрасываем скорость падения (если игрок использует PlayerController)
        var playerController = _playerTransform.GetComponent<PlayerController>();
        if (playerController != null) {
            playerController.SetVerticalVelocity(0f);
        }
    }

    public void ResetPlatform() {
        StopAllCoroutines();
        _isTriggered = false;
        _isPlayerFalling = false;
        _collider.enabled = true;
        _meshRenderer.enabled = true;
        _visualTransform.localPosition = _originalPosition;
    }
}