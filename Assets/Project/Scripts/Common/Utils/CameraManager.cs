using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class CameraManager : MonoBehaviour {
    public static CameraManager Instance { get; private set; }

    [Header("Player Camera")]
    [SerializeField] private CinemachineFreeLook _playerCamera;

    [Header("Priorities")]
    [SerializeField] private int _playerPriority = 10;
    [SerializeField] private int _dialoguePriority = 100;
    [SerializeField] private int _inactivePriority = 0;

    private CinemachineVirtualCamera _activeDialogueCamera;
    private int _lockCount = 0;
    private bool _isDialogueMode = false;

    private float _savedXAxis;
    private float _savedYAxis;

    private void Awake() {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        if (_playerCamera == null)
            _playerCamera = FindObjectOfType<CinemachineFreeLook>();
    }

    private void Start() {
        if (_playerCamera != null) _playerCamera.Priority = _playerPriority;
    }

    // --- ДИАЛОГИ / КИНЕМАТИК ---

    public void EnterDialogueMode(CinemachineVirtualCamera dialogueCam) {
        if (dialogueCam == null) return;

        if (_isDialogueMode && _activeDialogueCamera == dialogueCam) return;

        if (_isDialogueMode) ExitDialogueMode();

        // Запоминаем углы игрока
        if (_playerCamera != null) {
            _savedXAxis = _playerCamera.m_XAxis.Value;
            _savedYAxis = _playerCamera.m_YAxis.Value;
            FreezePlayerInput(); // Блокируем мышь сразу
        }

        _isDialogueMode = true;
        _activeDialogueCamera = dialogueCam;

        if (_playerCamera != null) {
            _playerCamera.Priority = _inactivePriority;
        }

        SetAllVirtualCamerasInactive(except: dialogueCam);
        dialogueCam.Priority = _dialoguePriority;
    }

    public void SwitchDialogueCamera(CinemachineVirtualCamera newCam) {
        if (!_isDialogueMode || newCam == null || newCam == _activeDialogueCamera) return;

        if (_activeDialogueCamera != null)
            _activeDialogueCamera.Priority = _inactivePriority;

        _activeDialogueCamera = newCam;
        SetAllVirtualCamerasInactive(except: newCam);
        newCam.Priority = _dialoguePriority;
    }

    public void ExitDialogueMode() {
        if (!_isDialogueMode) return;

        _isDialogueMode = false;

        if (_activeDialogueCamera != null) {
            _activeDialogueCamera.Priority = _inactivePriority;
            _activeDialogueCamera = null;
        }

        SetAllVirtualCamerasInactive(except: null);

        if (_playerCamera != null) {
            _playerCamera.Priority = _playerPriority;
            _playerCamera.enabled = true;

            _playerCamera.m_XAxis.Value = _savedXAxis;
            _playerCamera.m_YAxis.Value = _savedYAxis;

            // Ввод ОСТАЕТСЯ заблокированным. 
            // Мы разблокируем его только когда камера долетит.
        }
    }

    // --- LOCK (для артефактов, пазлов и т.д.) ---

    public void Lock() {
        _lockCount++;
        if (_lockCount == 1 && _playerCamera != null) {
            SetAllVirtualCamerasInactive(except: null);
            _playerCamera.Priority = _playerPriority;
            _playerCamera.enabled = true;
            FreezePlayerInput();
        }
    }

    public void Unlock() {
        _lockCount--;
        if (_lockCount <= 0) {
            _lockCount = 0;
            if (_playerCamera != null && !_isDialogueMode) {
                _playerCamera.Priority = _playerPriority;
                _playerCamera.enabled = true;
                UnfreezePlayerInput();
            }
        }
    }

    // --- УТИЛИТЫ ВВОДА ---

    public void FreezePlayerInput() {
        if (_playerCamera != null) {
            _playerCamera.m_XAxis.m_InputAxisName = "";
            _playerCamera.m_YAxis.m_InputAxisName = "";
        }
    }

    public void UnfreezePlayerInput() {
        // Не размораживаем, если мы всё ещё в диалоге или заблокированы
        if (_isDialogueMode || _lockCount > 0) return;

        if (_playerCamera != null) {
            _playerCamera.m_XAxis.m_InputAxisName = "Mouse X";
            _playerCamera.m_YAxis.m_InputAxisName = "Mouse Y";
        }
    }

    // --- ПРОЧЕЕ ---

    private void SetAllVirtualCamerasInactive(CinemachineVirtualCamera except) {
        var allCams = FindObjectsOfType<CinemachineVirtualCamera>(true);
        foreach (var cam in allCams) {
            if (cam == except) continue;
            cam.Priority = _inactivePriority;
        }
    }
}