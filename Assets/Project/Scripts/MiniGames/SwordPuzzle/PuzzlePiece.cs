using UnityEngine;
using UnityEngine.EventSystems;

public class PuzzlePiece : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler {
    public int pieceId;
    private Vector2 _startPosition;
    private Canvas _canvas;
    private RectTransform _rectTransform;
    private CanvasGroup _canvasGroup;
    private bool _initialized;

    public bool isPlaced { get; private set; }

    private void Awake() => Initialize();

    private void Initialize() {
        if (_initialized) return;
        _rectTransform = GetComponent<RectTransform>();
        _canvasGroup = GetComponent<CanvasGroup>();
        _canvas = GetComponentInParent<Canvas>(true);
        _startPosition = _rectTransform.anchoredPosition;
        _initialized = true;
    }

    public void OnBeginDrag(PointerEventData eventData) {
        if (isPlaced) return;
        Initialize();
        _canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData) {
        if (isPlaced) return;
        _rectTransform.anchoredPosition += eventData.delta / Mathf.Max(.001f, _canvas.scaleFactor);
    }

    public void OnEndDrag(PointerEventData eventData) {
        if (isPlaced) return;
        _canvasGroup.blocksRaycasts = true;
        if (SwordPuzzleManager.Instance != null) SwordPuzzleManager.Instance.TrySnap(this);
    }

    public void SnapToSlot(PuzzleSlot slot) {
        isPlaced = true;
        _canvasGroup.blocksRaycasts = false;
        _rectTransform.position = slot.transform.position;
    }

    public void ResetPiece() {
        Initialize();
        isPlaced = false;
        _rectTransform.anchoredPosition = _startPosition;
        _canvasGroup.blocksRaycasts = true;
    }
}
