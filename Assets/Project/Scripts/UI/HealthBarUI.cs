using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthBarUI : HealthBarBase {
    [Header("Text")]
    [SerializeField] private TMP_Text _text;
    [SerializeField] private bool _showText = true;

    [Header("Optional illustrated health states")]
    [SerializeField] private Image _stateImage;
    [SerializeField] private Sprite[] _stateFrames;

    protected override void UpdateBar(int current, int max) {
        if (_stateImage != null && _stateFrames != null && _stateFrames.Length == 5) {
            var frame = _stateFrames[SelectFrame(current, max)];
            if (_stateImage.sprite != frame)
                _stateImage.sprite = frame;
        } else {
            base.UpdateBar(current, max);
        }

        if (_showText && _text != null)
            _text.text = $"{current} / {max}";
    }

    private static int SelectFrame(int current, int max) {
        if (current <= 0 || max <= 0) return 4;
        long hundred = (long)current * 100;
        if (hundred <= (long)max * 10) return 3;
        if (hundred <= (long)max * 25) return 2;
        if (hundred <= (long)max * 50) return 1;
        return 0;
    }
}
