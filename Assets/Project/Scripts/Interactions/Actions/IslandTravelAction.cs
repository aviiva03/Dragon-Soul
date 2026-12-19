using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class IslandTravelAction : InteractAction {

    [Header("Travel Data")]
    [SerializeField] private IslandTravelData _travelData;

    [Header("UI")]
    [SerializeField] private CanvasGroup _fadeGroup;
    [SerializeField] private float _fadeTime = 1f;

    private bool _travelStarted;

    public override void Execute() {
        if (_travelStarted) return;
        if (_travelData == null || string.IsNullOrWhiteSpace(_travelData.sceneName) ||
            !Application.CanStreamedLevelBeLoaded(_travelData.sceneName)) {
            Debug.LogError("[Travel] Проверьте данные перехода и список сцен в Build Settings.", this);
            return;
        }

        _travelStarted = true;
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
            SaveSystem.SaveGame(_travelData.sceneName);
        }

        // 4. Загружаем сцену
        SceneManager.LoadScene(_travelData.sceneName);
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