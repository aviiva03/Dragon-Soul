using UnityEngine;

public class PlayerSpawner : MonoBehaviour {
    private static PlayerSpawner _instance;

    private void Awake() {
        // Если игрок уже существует (перешли из другой сцены) — удаляем дубликат
        if (_instance != null && _instance != this) {
            Destroy(gameObject);
            return;
        }

        // Делаем игрока бессмертным при смене сцен
        _instance = this;
        DontDestroyOnLoad(gameObject);
    }
}