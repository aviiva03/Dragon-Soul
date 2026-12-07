using UnityEngine;

public class PlayerSpawner : MonoBehaviour {
    private static PlayerSpawner _instance;

    private void Awake() {
        if (_instance != null && _instance != this) {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
    }
}