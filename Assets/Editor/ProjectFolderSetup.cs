#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public class ProjectFolderSetup {
    [MenuItem("Tools/Setup Project Folders")]
    public static void CreateFolders() {
        string[] folders = new string[] {
            "Art/Characters", "Art/Environments", "Art/UI",
            "Audio/SFX", "Audio/Music",
            "Materials", "Prefabs/Cards", "Prefabs/UI", "Prefabs/MapTiles", "Prefabs/Characters",
            "Scenes", "Scripts/Core", "Scripts/Cards", "Scripts/Combat", "Scripts/Map", "Scripts/Player", "Scripts/UI", "Scripts/SaveSystem",
            "ScriptableObjects/Cards", "ScriptableObjects/Tiles", "ScriptableObjects/Enemies", "ScriptableObjects/Player",
            "Resources", "Animations", "Fonts", "Plugins"
        };

        foreach (var folder in folders) {
            AssetDatabase.CreateFolder("Assets", folder);
        }

        AssetDatabase.Refresh();
        Debug.Log("Project folders created!");
    }
}
#endif

