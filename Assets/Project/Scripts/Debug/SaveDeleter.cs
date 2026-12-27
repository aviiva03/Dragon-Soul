using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveDeleter : MonoBehaviour {

    [Header("Временная кнопка для тестов")]
    [SerializeField] private bool _deleteSaveNow = false;

    [Header("Настройки")]
    [Tooltip("Имя первой сцены игры (например, Temple)")]
    [SerializeField] private string _firstSceneName = "Temple";

    [Tooltip("Сколько секунд блокировать сохранение после удаления (чтобы чекпоинты не пересоздали файл)")]
    [SerializeField] private float _saveLockDuration = 2f;

    private void Update() {
        if (_deleteSaveNow) {
            _deleteSaveNow = false;
            StartCoroutine(DeleteSaveRoutine());
        }
    }

    private IEnumerator DeleteSaveRoutine() {
        // 1. Блокируем сохранение
        SaveSystem.LockSaving();

        // 2. Удаляем файл
        SaveSystem.DeleteSave();

        // 3. Сбрасываем память
        if (PlayerProgress.Instance != null) {
            PlayerProgress.Instance.ResetProgress();
        }

        // 4. Грузим первую сцену
        SceneManager.LoadScene(_firstSceneName);

        // 5. Ждём, пока сцена загрузится и всё устаканится
        yield return new WaitForSeconds(_saveLockDuration);

        // 6. Разблокируем
        SaveSystem.UnlockSaving();
    }
}