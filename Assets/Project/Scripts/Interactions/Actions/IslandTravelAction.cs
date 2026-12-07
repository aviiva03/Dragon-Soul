using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class IslandTravelAction : InteractAction {

    [Header("Travel Data")]
    [SerializeField] private IslandTravelData _travelData;

    [Header("UI")]
    [SerializeField] private CanvasGroup _fadeGroup;
    [SerializeField] private float _fadeTime = 1f;

    public override void Execute() {
        StartCoroutine(TravelRoutine());
    }

    private IEnumerator TravelRoutine() {
        // 1. Блокируем игрока
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null) {
            player.ForceStopForCinematic();
            player.enabled = false;
        }

        // 2. Затемняем экран
        if (_fadeGroup != null) {
            yield return FadeUI(0f, 1f, _fadeTime);
        }

        // 3. Сохраняем игру
        if (PlayerProgress.Instance != null) {
            // Запоминаем, куда идем
            PlayerProgress.Instance.SetNextIsland(_travelData.islandID, _travelData.spawnPointID);
            SaveSystem.SaveGame();
        }

        // 4. Загружаем сцену
        if (!string.IsNullOrEmpty(_travelData.sceneName)) {
            SceneManager.LoadScene(_travelData.sceneName);
        } else {
            Debug.LogError("[Travel] Имя сцены пустое!");
        }
    }

    private IEnumerator FadeUI(float from, float to, float duration) {
        if (_fadeGroup == null) yield break;
        float elapsed = 0f;
        while (elapsed < duration) {
            elapsed += Time.unscaledDeltaTime;
            _fadeGroup.alpha = Mathf.Lerp(from, to, elapsed / duration);
            yield return null;
        }
        _fadeGroup.alpha = to;
    }
}