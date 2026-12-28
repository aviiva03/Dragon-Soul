using System.Collections;
using UnityEngine;
using Cinemachine;
using TMPro;

public class SwordShardsAction : InteractAction {

    [Header("Scene Objects")]
    [SerializeField] private GameObject _pastSceneRoot;
    [SerializeField] private CinemachineVirtualCamera _pastCamera;

    [Header("Sword Models")]
    [SerializeField] private GameObject _wholeSwordModel;
    [SerializeField] private GameObject _shardsModel;

    [Header("Characters")]
    [SerializeField] private TalkingAnimator _fatherAnim;
    [SerializeField] private TalkingAnimator _dashenYoungAnim;

    [Header("UI")]
    [SerializeField] private CanvasGroup _fadeGroup;
    [SerializeField] private CanvasGroup _filterGroup;
    [SerializeField] private TMP_Text _titleText;
    [SerializeField] private CanvasGroup _hudGroup;
    [SerializeField] private GameObject _abilityBarUI;
    [SerializeField] private DialogueData _memoryDialogue;

    [Header("Settings")]
    [SerializeField] private float _fadeTime = 1f;
    [SerializeField] private float _titleHoldTime = 2f;

    public override void Execute() {
        PlayerController player = FindObjectOfType<PlayerController>();

        if (player != null) {
            player.ForceStopForCinematic();
            player.enabled = false;
        }

        CursorUtils.Lock();
        StartCoroutine(CinematicSequence(player));
    }

    private IEnumerator CinematicSequence(PlayerController player) {
        SetPlayerVisible(player, false);

        if (_hudGroup != null) _hudGroup.alpha = 0f;
        if (_abilityBarUI != null) _abilityBarUI.SetActive(false);

        // 1. Затемняем экран перед переходом в прошлое
        yield return UIFader.Fade(_fadeGroup, 0f, 1f, _fadeTime);

        if (_pastSceneRoot != null) _pastSceneRoot.SetActive(true);
        if (_wholeSwordModel != null) _wholeSwordModel.SetActive(true);
        if (_shardsModel != null) _shardsModel.SetActive(false);

        if (_filterGroup != null) {
            _filterGroup.gameObject.SetActive(true);
            _filterGroup.alpha = 1f;
        }

        // Переключаем камеру (под черным экраном)
        if (CameraManager.Instance != null && _pastCamera != null) {
            CameraManager.Instance.EnterDialogueMode(_pastCamera);
        }

        yield return null;

        _titleText.text = "Прошлое...";
        _titleText.gameObject.SetActive(true);

        // Открываем экран в прошлом
        yield return UIFader.Fade(_fadeGroup, 1f, 0f, _fadeTime);
        yield return new WaitForSeconds(_titleHoldTime);
        _titleText.gameObject.SetActive(false);

        // 2. Диалог
        TalkingAnimator[] talkers = new TalkingAnimator[] { _fatherAnim, _dashenYoungAnim };
        DialogueManager.Instance.StartCinematicDialogue(_memoryDialogue, talkers);

        while (DialogueManager.Instance.IsDialogueActive) {
            yield return null;
        }

        if (_pastSceneRoot != null) _pastSceneRoot.SetActive(false);

        // 3. Пазл
        bool puzzleFinished = false;
        void OnCompleted() { puzzleFinished = true; }
        if (player != null) { player.ForceStopForCinematic(); player.enabled = false; }
        if (SwordPuzzleManager.Instance != null) {
            SwordPuzzleManager.Instance.OnPuzzleCompleted += OnCompleted;
            SwordPuzzleManager.Instance.StartPuzzle();
        } else {
            puzzleFinished = true;
        }

        while (!puzzleFinished) {
            yield return null;
        }
        if (SwordPuzzleManager.Instance != null) SwordPuzzleManager.Instance.OnPuzzleCompleted -= OnCompleted;

        // 4. ЗАТЕМНЯЕМ ЭКРАН ПЕРЕД ВОЗВРАТОМ (Пока камера еще в прошлом!)
        yield return UIFader.Fade(_fadeGroup, 0f, 1f, _fadeTime);

        // Меняем модели меча и фильтр, пока экран черный
        if (_wholeSwordModel != null) _wholeSwordModel.SetActive(false);
        if (_shardsModel != null) _shardsModel.SetActive(true);
        if (_filterGroup != null) _filterGroup.gameObject.SetActive(false);

        // 5. ВОЗВРАЩАЕМ КАМЕРУ (Экран все еще черный)
        if (CameraManager.Instance != null) {
            CameraManager.Instance.ExitDialogueMode();
            // Ждем, пока Cinemachine сделает свой блендинг. 
            // Даже если экран черный, ждем это время, чтобы камера успела встать на место.
            yield return new WaitForSeconds(1.5f);
        }

        var collapse = FindObjectOfType<JadeTempleFall>();
        SetPlayerVisible(player, true);
        if (player != null) {
            player.enabled = !collapse;
            if (collapse) collapse.PrepareLandingSave();
            if (PlayerProgress.Instance != null) PlayerProgress.Instance.GiveSword();
            if (player.Sword != null) {
                player.Sword.enabled = true;
                player.Sword.ShowOnPickup();
            }
        }

        yield return null;
        yield return null;

        _titleText.text = "Возвращение в настоящее...";
        _titleText.gameObject.SetActive(true);

        // 6. ОТКРЫВАЕМ ЭКРАН (Теперь камера уже точно на игроке)
        yield return UIFader.Fade(_fadeGroup, 1f, 0f, _fadeTime);
        yield return new WaitForSeconds(_titleHoldTime);

        _titleText.gameObject.SetActive(false);

        if (collapse && player) {
            if (_shardsModel && _shardsModel != gameObject) _shardsModel.SetActive(false);
            yield return collapse.Play(player, _titleText);
            player.enabled = true;
        }

        if (_hudGroup != null) _hudGroup.alpha = 1f;
        if (_abilityBarUI != null) _abilityBarUI.SetActive(true);

        CursorUtils.Lock();

        // 7. РАЗБЛОКИРУЕМ УПРАВЛЕНИЕ КАМЕРОЙ (Игрок уже всё видит и камера на месте)
        if (CameraManager.Instance != null) {
            CameraManager.Instance.UnfreezePlayerInput();
        }

        var interactable = GetComponent<InteractableObject>();
        if (interactable != null) {
            interactable.CompleteInteractionAndSave();
        } else {
            Destroy(gameObject);
        }
    }

    private void SetPlayerVisible(PlayerController player, bool visible) {
        if (player == null) return;
        var renderers = player.GetComponentsInChildren<Renderer>();
        foreach (var r in renderers) {
            if (r.GetComponentInParent<Sword>(true) == null) r.enabled = visible;
        }
    }
}
