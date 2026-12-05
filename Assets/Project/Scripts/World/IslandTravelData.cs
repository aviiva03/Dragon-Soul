using UnityEngine;

[CreateAssetMenu(fileName = "NewIslandTravel", menuName = "World/Island Travel Data")]
public class IslandTravelData : ScriptableObject {
    [Header("Identity")]
    public string islandID; // Уникальный ID (например, "RubyIsland")
    public string islandName; // Название для UI (например, "Рубиновый остров")

    [Header("Scene")]
    [Tooltip("Точное имя сцены в Build Settings")]
    public string sceneName;

    [Header("Spawn Point")]
    [Tooltip("Точка на новой сцене, где появится игрок")]
    public string spawnPointID; // Имя пустышки на новой сцене
}