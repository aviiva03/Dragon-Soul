using System.Collections;
using System.Collections.Generic;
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
    [SerializeField] private float _cameraBlendTime = 1.5f; // ����� ��������, ���� ������ �������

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

        // ����������� ������
        CinemachineVirtualCamera currentCamera = dialogueCamera;
        bool intro=dialogue.dialogueID=="IntroDialogue";
        if(intro)HideIntroForeground(dialogueCamera);
        if (isStandardDialogue && currentCamera != null && CameraManager.Instance != null) {
            CameraManager.Instance.EnterDialogueMode(currentCamera);
            // ����, ���� ������ ������� (���������� ����� �� Cinemachine Brain, ���� �������� ���)
            yield return new WaitForSeconds(_cameraBlendTime);
        }

        string currentNodeId = dialogue.startNodeId;

        while (!string.IsNullOrEmpty(currentNodeId) && currentNodeId != "END") {
            DialogueNode node = dialogue.GetNode(currentNodeId);
            if (node == null) break;

            yield return TryChangeCamera(node.overrideCameraName, dialogueCamera, currentCamera);
            currentCamera = _currentCameraCache;
            if(intro && currentCamera!=dialogueCamera)RestoreIntroForeground();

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

        // ���������� ������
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

        RestoreIntroForeground();
        CursorUtils.Lock();

        if (!string.IsNullOrEmpty(dialogue.dialogueID) && PlayerProgress.Instance != null) {
            PlayerProgress.Instance.RegisterDialogueCompleted(dialogue.dialogueID);
        }

        IsDialogueActive = false;
        if (objectToDestroy != null) Destroy(objectToDestroy);
    }

    // The opening camera sits inside the new bamboo grove. Hide only nearby foliage
    // while that camera is in use, then restore exactly the same landscape.
    readonly List<Renderer> _introForeground=new List<Renderer>();
    Light _introFill;
    void HideIntroForeground(CinemachineVirtualCamera camera) {
        RestoreIntroForeground();
        if(!camera)return;
        var origin=camera.transform.position;
        if(_playerController){
            var foot=_playerController.transform.position;
            Vector3 toCamera=(origin-foot).normalized;
            _introFill=new GameObject("Biyu intro soft fill").AddComponent<Light>();
            _introFill.transform.position=foot+Vector3.up*2.35f+toCamera*1.65f;
            _introFill.type=LightType.Point;
            _introFill.color=new Color(1f,.88f,.72f);
            _introFill.range=7f;
            _introFill.intensity=4.5f;
            _introFill.shadows=LightShadows.None;
        }
        var seen=new HashSet<Renderer>();
        foreach(var t in FindObjectsOfType<Transform>()){
            if(!t.name.StartsWith("Bamboo",System.StringComparison.OrdinalIgnoreCase))continue;
            var delta=t.position-origin;delta.y=0;
            if(delta.sqrMagnitude>49f)continue;
            foreach(var r in t.GetComponentsInChildren<Renderer>()){
                if(!r.enabled||!seen.Add(r))continue;
                _introForeground.Add(r);r.enabled=false;
            }
        }
    }
    void RestoreIntroForeground(){
        foreach(var r in _introForeground)if(r)r.enabled=true;
        _introForeground.Clear();
        if(_introFill){_introFill.enabled=false;Destroy(_introFill.gameObject);_introFill=null;}
    }
    void OnDisable()=>RestoreIntroForeground();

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