using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveDeleter : MonoBehaviour {

    [Header("Временная кнопка для тестов")]
    [SerializeField] private bool _deleteSaveNow = false;

    [Header("Настройки")]
    [Tooltip("Имя первой сцены игры (например, Temple)")]
    [SerializeField] private string _firstSceneName = "Temple";

    private void Update() {
        if (_deleteSaveNow) {
            _deleteSaveNow = false;

            // 1. Удаляем файл
            SaveSystem.DeleteSave();

            // 2. Сбрасываем данные в памяти (чтобы DontDestroyOnLoad не сохранил старые данные)
            if (PlayerProgress.Instance != null) {
                PlayerProgress.Instance.ResetProgress();
            }

            // 3. Грузим первую сцену
            SceneManager.LoadScene(_firstSceneName);
        }
    }
}