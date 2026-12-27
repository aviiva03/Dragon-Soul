using UnityEngine;

public class CursorLockManager : MonoBehaviour {

    [SerializeField] private bool _lockOnStart = true;

    private void Start() {
        if (_lockOnStart) CursorUtils.Lock();
    }

    private void Update() {
        if (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive) return;

        bool puzzleActive = (SwordPuzzleManager.Instance != null && SwordPuzzleManager.Instance.IsPuzzleActive)
                         || JadeSecrets.Reading;

        if (puzzleActive) {
            CursorUtils.Unlock();
            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape)) CursorUtils.Unlock();
        if (Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked) CursorUtils.Lock();
    }
}