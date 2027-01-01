using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class DialogueUI : MonoBehaviour {

    [Header("UI Elements")]
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private TMP_Text _speakerNameText;
    [SerializeField] private TMP_Text _dialogueText;

    [Header("Choices")]
    [SerializeField] private Transform _choicesContainer;
    [SerializeField] private GameObject _choiceButtonPrefab;

    [Header("Settings")]
    [SerializeField] private float _fadeDuration = 0.3f;
    [SerializeField] private float _typeSpeed = 0.03f;

    private bool _isTyping;
    private bool _advanceInputHeld;
    private bool _advanceRequested;
    private bool _isWaitingForChoice;
    private bool _isTextFullyRevealed;
    private int _selectedChoiceIndex = -1;

    private void Awake() {
        DialogueFrameGraphic.Attach(_canvasGroup);
        // Keep the text inside the gold border even on the longest dialogue nodes.
        var panel=(RectTransform)_canvasGroup.transform;
        panel.sizeDelta=new Vector2(panel.sizeDelta.x,360f);
        panel.anchoredPosition=new Vector2(panel.anchoredPosition.x,215f);
        var speaker=_speakerNameText.rectTransform;
        speaker.anchorMin=speaker.anchorMax=new Vector2(0,1);
        speaker.pivot=new Vector2(0,1);
        speaker.anchoredPosition=new Vector2(72,-56);
        speaker.sizeDelta=new Vector2(1050,43);
        var body=_dialogueText.rectTransform;
        body.anchorMin=Vector2.zero;body.anchorMax=Vector2.one;
        body.offsetMin=new Vector2(75,49);
        body.offsetMax=new Vector2(-75,-108);
        _dialogueText.enableAutoSizing=true;
        _dialogueText.fontSizeMin=24;
        _dialogueText.fontSizeMax=39;
        _dialogueText.overflowMode=TextOverflowModes.Overflow;
        var choiceRect=_choicesContainer as RectTransform;
        if(choiceRect)choiceRect.anchoredPosition=new Vector2(choiceRect.anchoredPosition.x,370);
        _speakerNameText.color = new Color(1f, .83f, .45f);
        _dialogueText.color = new Color(1f, .95f, .83f);
        _canvasGroup.alpha = 0f;
        _choicesContainer.gameObject.SetActive(false);
    }

    public IEnumerator ShowNodeRoutine(DialogueNode node) {
        gameObject.SetActive(true);

        _dialogueText.text = "";
        _choicesContainer.gameObject.SetActive(false);
        ClearChoiceButtons();

        _advanceRequested = false;
        _isWaitingForChoice = false;
        _selectedChoiceIndex = -1;
        _isTextFullyRevealed = false;

        if (string.IsNullOrEmpty(node.speakerName)) {
            _speakerNameText.gameObject.SetActive(false);
        } else {
            _speakerNameText.gameObject.SetActive(true);
            _speakerNameText.text = node.speakerName;
        }

        yield return FadeRoutine(0f, 1f);

        _isTyping = true;
        foreach (char letter in node.text.ToCharArray()) {
            if (_advanceRequested) {
                _dialogueText.text = node.text;
                break;
            }
            _dialogueText.text += letter;
            yield return new WaitForSecondsRealtime(_typeSpeed);
        }
        _isTyping = false;
        _dialogueText.text = node.text;

        _isTextFullyRevealed = true;
        _advanceRequested = false;

        if (node.choices != null && node.choices.Count > 0) {
            ShowChoices(node.choices);
            _isWaitingForChoice = true;

            while (_selectedChoiceIndex == -1) {
                yield return null;
            }

            _isWaitingForChoice = false;
            _choicesContainer.gameObject.SetActive(false);
        } else {
            while (!_advanceRequested) {
                yield return null;
            }
        }

        yield return FadeRoutine(1f, 0f);
        gameObject.SetActive(false);
    }

    private void Update() {
        if (!gameObject.activeSelf) return;
        var keyboard=Keyboard.current;
        var mouse=Mouse.current;
        bool held=(keyboard!=null&&(keyboard.spaceKey.isPressed||keyboard.enterKey.isPressed))||
                  (mouse!=null&&mouse.leftButton.isPressed);
        bool advancePressed=(keyboard!=null&&(keyboard.spaceKey.wasPressedThisFrame||keyboard.enterKey.wasPressedThisFrame))||
                            (mouse!=null&&mouse.leftButton.wasPressedThisFrame)||(held&&!_advanceInputHeld);
        _advanceInputHeld=held;
        if (_isWaitingForChoice) return;

        if (advancePressed) {
            if (_isTyping) {
                _advanceRequested = true;
            } else if (_isTextFullyRevealed && (_choicesContainer.gameObject.activeSelf == false)) {
                _advanceRequested = true;
            }
        }
    }

    private void ShowChoices(List<DialogueChoice> choices) {
        _choicesContainer.gameObject.SetActive(true);

        for (int i = 0; i < choices.Count; i++) {
            int index = i;
            GameObject btnObj = Instantiate(_choiceButtonPrefab, _choicesContainer);

            TMP_Text btnText = btnObj.GetComponentInChildren<TMP_Text>();
            if (btnText != null) {
                btnText.text = choices[i].choiceText;
                btnText.color=new Color(1f,.95f,.81f);
            }

            Button btn = btnObj.GetComponent<Button>();
            if (btn != null) {
                var colors=btn.colors;
                var image=btnObj.GetComponent<Image>();
                if(image)image.color=new Color(.29f,.145f,.075f);
                btn.transition=Selectable.Transition.ColorTint;
                colors.normalColor=Color.white;
                colors.highlightedColor=new Color(1f,.88f,.64f);
                colors.pressedColor=new Color(.74f,.61f,.41f);
                colors.selectedColor=colors.highlightedColor;
                btn.colors=colors;
                btn.onClick.AddListener(() => {
                    _selectedChoiceIndex = index;
                });
            }
        }
    }

    private void ClearChoiceButtons() {
        foreach (Transform child in _choicesContainer) {
            Destroy(child.gameObject);
        }
    }

    public int GetSelectedChoiceIndex() => _selectedChoiceIndex;

    private IEnumerator FadeRoutine(float from, float to) {
        float elapsed = 0f;
        while (elapsed < _fadeDuration) {
            elapsed += Time.unscaledDeltaTime;
            _canvasGroup.alpha = Mathf.Lerp(from, to, elapsed / _fadeDuration);
            yield return null;
        }
        _canvasGroup.alpha = to;
    }
}