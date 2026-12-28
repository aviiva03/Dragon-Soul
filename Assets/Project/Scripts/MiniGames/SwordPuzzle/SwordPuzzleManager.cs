using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwordPuzzleManager : MonoBehaviour {
    public static SwordPuzzleManager Instance { get; private set; }

    [Header("Settings")]
    [SerializeField] private float _snapDistance = 150f;
    [SerializeField] private GameObject _assembledSwordImage;

    [Header("UI")]
    [SerializeField] private Transform _piecesParent;
    [SerializeField] private Transform _slotsParent;
    [SerializeField] private GameObject _puzzlePanel;

    public event Action OnPuzzleCompleted;

    private readonly List<PuzzlePiece> _pieces = new List<PuzzlePiece>();
    private readonly List<PuzzleSlot> _slots = new List<PuzzleSlot>();
    private int _piecesPlaced;
    private bool _finishing;

    public bool IsPuzzleActive => _puzzlePanel != null && _puzzlePanel.activeSelf;

    private void Awake() {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void OnDestroy() {
        if (Instance == this) Instance = null;
    }

    private void Start() {
        if (_assembledSwordImage != null) _assembledSwordImage.SetActive(false);
        if (_puzzlePanel != null) _puzzlePanel.SetActive(false);
    }

    public void StartPuzzle() {
        if (_puzzlePanel == null || _piecesParent == null || _slotsParent == null) {
            Debug.LogError("Sword puzzle UI is not connected.", this);
            return;
        }
        StopAllCoroutines();
        _finishing = false;
        _piecesPlaced = 0;
        _puzzlePanel.SetActive(true);
        Canvas.ForceUpdateCanvases();
        _pieces.Clear();
        _slots.Clear();
        _pieces.AddRange(_piecesParent.GetComponentsInChildren<PuzzlePiece>(true));
        _slots.AddRange(_slotsParent.GetComponentsInChildren<PuzzleSlot>(true));
        foreach (var piece in _pieces) piece.ResetPiece();
        foreach (var slot in _slots) slot.ResetSlot();
        if (_assembledSwordImage != null) _assembledSwordImage.SetActive(false);
        CursorUtils.Unlock();
    }

    public void TrySnap(PuzzlePiece piece) {
        if (!IsPuzzleActive || _finishing || !piece || piece.isPlaced || !_pieces.Contains(piece)) return;
        PuzzleSlot nearest = null;
        float best = float.MaxValue;
        foreach (var slot in _slots) {
            float distance = Vector2.Distance(piece.transform.position, slot.transform.position);
            if (distance < best) { best = distance; nearest = slot; }
        }
        var canvas = piece.GetComponentInParent<Canvas>();
        float scale = canvas != null ? Mathf.Max(.001f, canvas.scaleFactor) : 1f;
        if (nearest == null || nearest.isFilled || nearest.slotId != piece.pieceId || best >= _snapDistance * scale) return;
        piece.SnapToSlot(nearest);
        nearest.FillSlot();
        _piecesPlaced++;
        if (_pieces.Count > 0 && _piecesPlaced == _pieces.Count) {
            _finishing = true;
            if (_assembledSwordImage != null) _assembledSwordImage.SetActive(true);
            StartCoroutine(FinishPuzzleRoutine());
        }
    }

    private IEnumerator FinishPuzzleRoutine() {
        yield return new WaitForSecondsRealtime(1.5f);
        if (_puzzlePanel != null) _puzzlePanel.SetActive(false);
        CursorUtils.Lock();
        OnPuzzleCompleted?.Invoke();
    }
}
