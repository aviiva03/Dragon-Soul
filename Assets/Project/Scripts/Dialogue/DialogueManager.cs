using System.Collections;
using UnityEngine;
using Cinemachine;

public class DialogueManager : MonoBehaviour {
    public static DialogueManager Instance { get; private set; }

    [Header("References")]
    [SerializeField] private DialogueUI _dialogueUI;
    [SerializeField] private PlayerController _playerController;
    [SerializeField] private CanvasGroup _hudCanvasGroup;

    [Header("Settings")]
    [SerializeField] private float _hudFadeDuration = 0.3f;
    [SerializeField] private float _cameraBlendTime = 1.5f; // Время ожидания, пока камера долетит

    public bool IsDialogueActive { get; private set; }

    private void Awake() {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;
    }

    public void StartDialogue(DialogueData dialogue, CinemachineVirtualCamera dialogueCamera, GameObject objectToDestroy = null, Transform playerTeleportPoint = null, TalkingAnimator[] charactersToAnimate = null) {
        if (IsDialogueActive) return;
        StartCoroutine(DialogueRoutine(dialogue, dialogueCamera, objectToDestroy, playerTeleportPoint, true, charactersToAnimate));
    }

    public void StartCinematicDialogue(DialogueData dialogue, TalkingAnimator[] charactersToAnimate = null) {
        if (IsDialogueActive) return;
        StartCoroutine(DialogueRoutine(dialogue, null, null, null, false, charactersToAnimate));
    }

    private IEnumerator DialogueRoutine(DialogueData dialogue, CinemachineVirtualCamera dialogueCamera, GameObject objectToDestroy, Transform playerTeleportPoint, bool isStandardDialogue, TalkingAnimator[] charactersToAnimate) {
        IsDialogueActive = true;

        if (_playerController != null) {
            _playerController.ForceStopForCinematic();
            _playerController.enabled = false;
        }

        Vector3 originalPosition = Vector3.zero;
        Quaternion originalRotation = Quaternion.identity;

        if (isStandardDialogue && playerTeleportPoint != null && _playerController != null) {
            originalPosition = _playerController.transform.position;
            originalRotation = _playerController.transform.rotation;
            TeleportUtils.Teleport(_playerController.transform, playerTeleportPoint.position, playerTeleportPoint.rotation);
        }

        if (isStandardDialogue) {
            yield return UIFader.Fade(_hudCanvasGroup, 1f, 0f, _hudFadeDuration);
        }

        CursorUtils.Unlock();

        // ПЕРЕКЛЮЧАЕМ КАМЕРУ
        CinemachineVirtualCamera currentCamera = dialogueCamera;
        if (isStandardDialogue && currentCamera != null && CameraManager.Instance != null) {
            CameraManager.Instance.EnterDialogueMode(currentCamera);
            // Ждем, пока камера долетит (используем время из Cinemachine Brain, либо заданное тут)
            yield return new WaitForSeconds(_cameraBlendTime);
        }

        string currentNodeId = dialogue.startNodeId;

        while (!string.IsNullOrEmpty(currentNodeId) && currentNodeId != "END") {
            DialogueNode node = dialogue.GetNode(currentNodeId);
            if (node == null) break;

            yield return TryChangeCamera(node.overrideCameraName, dialogueCamera, currentCamera);
            currentCamera = _currentCameraCache;

            UpdateGestures(charactersToAnimate, node.speakerName);
            yield return _dialogueUI.ShowNodeRoutine(node);

            if (node.choices != null && node.choices.Count > 0) {
                int choiceIndex = _dialogueUI.GetSelectedChoiceIndex();
                currentNodeId = node.choices[choiceIndex].nextNodeId;
            } else {
                currentNodeId = node.nextNodeId;
            }
        }

        if (charactersToAnimate != null) {
            foreach (var character in charactersToAnimate) {
                if (character != null) character.StopTalking();
            }
        }

        // ВОЗВРАЩАЕМ КАМЕРУ
        if (isStandardDialogue && CameraManager.Instance != null) {
            CameraManager.Instance.ExitDialogueMode();
            yield return new WaitForSeconds(_cameraBlendTime);

            CameraManager.Instance.UnfreezePlayerInput();
        }

        if (isStandardDialogue && playerTeleportPoint != null && _playerController != null) {
            TeleportUtils.Teleport(_playerController.transform, originalPosition, originalRotation);
        }

        if (_playerController != null) _playerController.enabled = true;

        if (isStandardDialogue) {
            yield return UIFader.Fade(_hudCanvasGroup, 0f, 1f, _hudFadeDuration);
        }

        CursorUtils.Lock();

        if (!string.IsNullOrEmpty(dialogue.dialogueID) && PlayerProgress.Instance != null) {
            PlayerProgress.Instance.RegisterDialogueCompleted(dialogue.dialogueID);
        }

        IsDialogueActive = false;
        if (objectToDestroy != null) Destroy(objectToDestroy);
    }

    private CinemachineVirtualCamera _currentCameraCache;

    private IEnumerator TryChangeCamera(string overrideCameraName, CinemachineVirtualCamera defaultCamera, CinemachineVirtualCamera currentCamera) {
        _currentCameraCache = currentCamera;

        if (string.IsNullOrEmpty(overrideCameraName)) yield break;

        GameObject camObj = GameObject.Find(overrideCameraName);
        if (camObj != null) {
            CinemachineVirtualCamera newCam = camObj.GetComponent<CinemachineVirtualCamera>();
            if (newCam != null && newCam != currentCamera) {
                _currentCameraCache = newCam;
                if (CameraManager.Instance != null) CameraManager.Instance.SwitchDialogueCamera(newCam);
                yield return new WaitForSeconds(_cameraBlendTime);
            }
        }
    }

    private void UpdateGestures(TalkingAnimator[] characters, string speakerName) {
        if (characters == null) return;
        foreach (var character in characters) {
            if (character != null) character.StopTalking();
        }
        foreach (var character in characters) {
            if (character != null && character.CharacterName == speakerName) {
                character.StartTalking();
                break;
            }
        }
    }
}