using System.Collections.Generic;
using UnityEngine;

public class IslandSpawnManager : MonoBehaviour {
    [System.Serializable]
    public class SpawnPoint {
        public string id;
        public Transform point;
    }

    [SerializeField] private List<SpawnPoint> _spawnPoints;

    private void Start() {
        // 1. Ищем игрока
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player == null) {
            Debug.LogError("[Spawn] Игрок не найден! Убедись, что он есть в сцене или перенесся.");
            return;
        }

        // 2. ВКЛЮЧАЕМ КОНТРОЛЛЕР И АНИМАТОР (то, что мы выключили при переходе)
        var playerController = player.GetComponent<PlayerController>();
        var playerAnimator = player.GetComponent<PlayerAnimator>();

        if (playerController != null) playerController.enabled = true;
        if (playerAnimator != null) playerAnimator.enabled = true;

        // 3. Находим точку спавна по ID
        if (PlayerProgress.Instance != null && !string.IsNullOrEmpty(PlayerProgress.Instance.SpawnPointID)) {
            string targetID = PlayerProgress.Instance.SpawnPointID;
            Transform spawn = _spawnPoints.Find(p => p.id == targetID)?.point;

            if (spawn != null) {
                if (GameManager.Instance != null) GameManager.Instance.SetRespawnPoint(spawn);
                if (GameManager.Instance != null && PlayerProgress.Instance.TryGetPlayerPosition(out _, out _)) return;

                // Телепортируем игрока
                var cc = player.GetComponent<CharacterController>();
                if (cc != null) cc.enabled = false;

                player.transform.position = spawn.position;
                player.transform.rotation = spawn.rotation;

                if (cc != null) cc.enabled = true;

                Debug.Log($"[Spawn] Игрок телепортирован в точку {targetID}");
            } else {
                Debug.LogWarning($"[Spawn] Точка спавна с ID '{targetID}' не найдена!");
            }
        }

        // 4. Сохраняем текущую позицию как чекпоинт
        if (PlayerProgress.Instance != null && GameManager.Instance != null) {
            GameManager.Instance.SavePlayerLocation();
        }
    }
}