using System.IO;
using UnityEngine;

public static class SaveSystem {

    private static string SavePath => Application.persistentDataPath + "/savegame.json";

    public static void SaveGame() {
        if (PlayerProgress.Instance == null) return;

        GameData data = PlayerProgress.Instance.GetSaveData();
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(SavePath, json);
    }

    public static bool HasSaveGame() {
        return File.Exists(SavePath);
    }

    public static GameData LoadGame() {
        if (!HasSaveGame()) {
            return new GameData();
        }

        try {
            string json = File.ReadAllText(SavePath);
            return JsonUtility.FromJson<GameData>(json);
        } catch (System.Exception) {
            return new GameData();
        }
    }

    public static void DeleteSave() {
        if (HasSaveGame()) {
            File.Delete(SavePath);
        }
    }
}