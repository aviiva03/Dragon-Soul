using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveLoader : MonoBehaviour {
    private void Awake() {
        DontDestroyOnLoad(gameObject);
    }

    private void Start() {
        GameData loadedData = SaveSystem.LoadGame();

        // Загружаем прогресс
        if (PlayerProgress.Instance != null) {
            PlayerProgress.Instance.LoadFromData(loadedData);
        }

        // Если в сейве записана другая сцена (Рубиновый остров), загружаем её
        if (!string.IsNullOrEmpty(loadedData.currentSceneName) && loadedData.currentSceneName != SceneManager.GetActiveScene().name) {
            Debug.Log($"[Save] Загружаем сохраненную сцену: {loadedData.currentSceneName}");
            SceneManager.LoadScene(loadedData.currentSceneName);
        }
    }
}