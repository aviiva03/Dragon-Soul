using UnityEngine;
using TMPro;

public class HealthBarUI : HealthBarBase {

    [Header("Text")]
    [SerializeField] private TMP_Text _text;
    [SerializeField] private bool _showText = true;

    protected override void UpdateBar(int current, int max) {
        base.UpdateBar(current, max);

        if (_showText && _text != null)
            _text.text = $"{current} / {max}";
    }
}