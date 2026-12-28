using System.Collections;
using UnityEngine;

public class Sword : MonoBehaviour {
    [Header("References")]
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _appearSound;
    [SerializeField] private AudioClip _disappearSound;

    [Header("Positions (Sockets)")]
    [SerializeField] private Transform _handSocket;
    [SerializeField] private Transform _backSocket;

    [Header("Settings")]
    [SerializeField] private float _idleTimeToSheath = 3f;

    private Coroutine _sheathRoutine;
    private bool _isInHand;
    private bool _hasSword;
    private PlayerController _owner;
    private Renderer[] _renderers;
    private bool IsOwned => _owner != null && _owner.Sword == this;
    private bool Unlocked => PlayerProgress.Instance != null && PlayerProgress.Instance.HasSword;

    private void Awake() {
        _owner = GetComponentInParent<PlayerController>(true);
        _renderers = GetComponentsInChildren<Renderer>(true);
        SetVisible(false);
        // Only the sword referenced by the controller is the playable weapon.
        if (_owner != null && !IsOwned) {
            gameObject.SetActive(false);
        }
    }

    private void Start() => RefreshOwnership();
    private void LateUpdate() => RefreshOwnership();

    public void RefreshOwnership() {
        if (_owner == null) _owner = GetComponentInParent<PlayerController>(true);
        if (_owner != null && !IsOwned) { SetVisible(false); return; }
        if (!IsOwned || !Unlocked) {
            if (_sheathRoutine != null) { StopCoroutine(_sheathRoutine); _sheathRoutine = null; }
            _hasSword = false;
            _isInHand = false;
            SetVisible(false);
            return;
        }
        if (!_hasSword) {
            _hasSword = true;
            EquipSword();
        }
        SetVisible(true);
    }

    private void SetVisible(bool visible) {
        if (_renderers == null) _renderers = GetComponentsInChildren<Renderer>(true);
        foreach (var renderer in _renderers) if (renderer) renderer.forceRenderingOff = !visible;
    }

    public void ShowOnPickup() {
        if (!Unlocked) return;
        if (_owner == null) _owner = GetComponentInParent<PlayerController>(true);
        if (!IsOwned) return;
        gameObject.SetActive(true);
        _hasSword = true;
        SetVisible(true);
        Appear();
        AttackFinished();
    }

    private void EquipSword() {
        if (_backSocket != null) {
            transform.SetParent(_backSocket);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
        }
        _isInHand = false;
    }

    public void Appear() {
        if (!IsOwned || !Unlocked || !_hasSword) return;
        if (_sheathRoutine != null) StopCoroutine(_sheathRoutine);
        if (_audioSource != null && _appearSound != null)
            _audioSource.PlayOneShot(_appearSound);
        if (_handSocket != null) {
            transform.SetParent(_handSocket);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
        }
        _isInHand = true;
    }

    public void AttackFinished() {
        if (!IsOwned || !Unlocked || !_hasSword || !_isInHand) return;
        if (_sheathRoutine != null) StopCoroutine(_sheathRoutine);
        _sheathRoutine = StartCoroutine(SheathTimerRoutine());
    }

    private IEnumerator SheathTimerRoutine() {
        yield return new WaitForSeconds(_idleTimeToSheath);
        if (_audioSource != null && _disappearSound != null)
            _audioSource.PlayOneShot(_disappearSound);
        EquipSword();
        _sheathRoutine = null;
    }
}
