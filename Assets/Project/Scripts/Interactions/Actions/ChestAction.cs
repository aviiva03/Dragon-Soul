using System.Collections;
using UnityEngine;
using Cinemachine;
using UnityEngine.UI;

public class ChestAction : InteractAction {

    [Header("Chest Settings")]
    [SerializeField] private Animator _chestAnimator;
    [SerializeField] private string _openTriggerName = "Open";

    [Header("Artifact UI")]
    [SerializeField] private CanvasGroup _artifactPanel;
    [SerializeField] private Image _artifactImage;
    [SerializeField] private Sprite _artifactSprite;
    [SerializeField] private float _artifactShowTime = 2.5f;

    [Header("Biyu Settings")]
    [SerializeField] private GameObject _biuModel;
    [SerializeField] private TalkingAnimator _biuAnimator;

    [Header("Dialogue")]
    [SerializeField] private DialogueData _memoryDialogue;
    [SerializeField] private CinemachineVirtualCamera _memoryCamera;

    [Header("Player Position")]
    [SerializeField] private Transform _playerTeleportPoint;

    public override void Execute() {
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null) {
            player.ForceStopForCinematic();
            player.enabled = false;
        }

        if (CameraManager.Instance != null) CameraManager.Instance.Lock();
        CursorUtils.Lock();

        StartCoroutine(ChestRoutine(player));
    }

    private IEnumerator ChestRoutine(PlayerController player) {
        // 1. Анимация сундука
        if (_chestAnimator != null && !string.IsNullOrEmpty(_openTriggerName)) {
            _chestAnimator.SetTrigger(_openTriggerName);
            yield return new WaitForSeconds(1.0f);
        } else {
            yield return new WaitForSeconds(1.0f);
        }

        // 2. Артефакт
        if (_artifactPanel != null) {
            if (_artifactImage != null && _artifactSprite != null) _artifactImage.sprite = _artifactSprite;

            _artifactPanel.gameObject.SetActive(true);
            yield return UIFader.Fade(_artifactPanel, 0f, 1f, 0.5f);
            yield return new WaitForSeconds(_artifactShowTime);
            yield return UIFader.Fade(_artifactPanel, 1f, 0f, 0.5f);
            _artifactPanel.gameObject.SetActive(false);
        }

        // 3. Телепорт
        if (_playerTeleportPoint != null && player != null) {
            TeleportUtils.Teleport(player.transform, _playerTeleportPoint.position, _playerTeleportPoint.rotation);
        }

        if (_biuModel != null) _biuModel.SetActive(true);

        // 4. Диалог
        if (DialogueManager.Instance != null && _memoryDialogue != null) {
            TalkingAnimator[] characters = null;
            if (_biuAnimator != null) characters = new TalkingAnimator[] { _biuAnimator };

            DialogueManager.Instance.StartDialogue(_memoryDialogue, _memoryCamera, null, null, characters);

            while (DialogueManager.Instance.IsDialogueActive) {
                yield return null;
            }
        }

        if (_biuModel != null) _biuModel.SetActive(false);

        // 5. Выдача способности
        if (PlayerProgress.Instance != null) PlayerProgress.Instance.GiveDragonClaw();
        if (AbilityManager.Instance != null) AbilityManager.Instance.UnlockAbility("Biyu_Attack");

        var interactable = GetComponent<InteractableObject>();
        if (interactable != null) interactable.CompleteInteractionAndSave();

        CursorUtils.Lock();
        if (player != null) player.enabled = true;

        if (CameraManager.Instance != null) CameraManager.Instance.Unlock();
    }
}