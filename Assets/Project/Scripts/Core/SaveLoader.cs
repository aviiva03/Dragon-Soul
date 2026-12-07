using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveLoader : MonoBehaviour {
    private void Awake() {
        DontDestroyOnLoad(gameObject);
    }

    private void Start() {
        GameData loadedData = SaveSystem.LoadGame();

        if (PlayerProgress.Instance != null) {
            PlayerProgress.Instance.LoadFromData(loadedData);
        }

        if (!string.IsNullOrEmpty(loadedData.currentSceneName) && loadedData.currentSceneName != SceneManager.GetActiveScene().name) {
            SceneManager.LoadScene(loadedData.currentSceneName);
        }
    }
}