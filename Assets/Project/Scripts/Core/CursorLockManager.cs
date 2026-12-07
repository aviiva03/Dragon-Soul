using UnityEngine;

public class CursorLockManager : MonoBehaviour {

    [SerializeField] private bool _lockOnStart = true;

    private void Start() {
        if (_lockOnStart) CursorUtils.Lock();
    }

    private void Update() {
        if (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive) return;

        if (SwordPuzzleManager.Instance != null && SwordPuzzleManager.Instance.IsPuzzleActive) {
            CursorUtils.Unlock();
            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape)) CursorUtils.Unlock();
        if (Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked) CursorUtils.Lock();
    }
}