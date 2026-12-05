using UnityEngine;

public class Checkpoint : MonoBehaviour {
    [Tooltip("Уникальный ID чекпоинта (например, Island1_Bridge)")]
    [SerializeField] private string _checkpointID;

    [Tooltip("Если true — этот чекпоинт меняет текущий остров (используется при переходе)")]
    [SerializeField] private bool _isIslandTransition = false;

    [Tooltip("Если это переход между островами — ID нового острова")]
    [SerializeField] private string _nextIslandID;

    private void OnTriggerEnter(Collider other) {
        if (!other.CompareTag("Player")) return;

        if (GameManager.Instance != null) {
            // 1. Меняем точку респавна
            GameManager.Instance.SetRespawnPoint(transform);

            // 2. Если это переход между островами — запоминаем новый остров
            if (_isIslandTransition && PlayerProgress.Instance != null && !string.IsNullOrEmpty(_nextIslandID)) {
                PlayerProgress.Instance.SetNextIsland(_nextIslandID, _checkpointID);
            }

            // 3. Сохраняем позицию
            GameManager.Instance.SavePlayerLocation();
            Debug.Log($"[Checkpoint] Игра сохранена на чекпоинте {_checkpointID}");

            // 4. Отключаем коллайдер
            GetComponent<Collider>().enabled = false;
        }
    }
}