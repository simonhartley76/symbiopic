using UnityEngine;
using UnityEditor;

/// <summary>
/// Editor script for manually creating and managing tilemaps
/// </summary>
[CustomEditor(typeof(TileMapManager))]
public class TileMapEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        
        TileMapManager tileMapManager = (TileMapManager)target;
        
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Manual Tilemap Creation", EditorStyles.boldLabel);
        
        if (GUILayout.Button("Create Manual Tilemap"))
        {
            tileMapManager.CreateManualTilemap();
        }
        
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Individual Tile Creation", EditorStyles.boldLabel);
        
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("X Position:", GUILayout.Width(80));
        int xPos = EditorGUILayout.IntField(0, GUILayout.Width(50));
        EditorGUILayout.LabelField("Y Position:", GUILayout.Width(80));
        int yPos = EditorGUILayout.IntField(0, GUILayout.Width(50));
        EditorGUILayout.EndHorizontal();
        
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("Tile Type:", GUILayout.Width(80));
        TileType tileType = (TileType)EditorGUILayout.EnumPopup(TileType.Forest, GUILayout.Width(100));
        EditorGUILayout.EndHorizontal();
        
        if (GUILayout.Button("Create Tile at Position"))
        {
            tileMapManager.CreateTileAt(xPos, yPos, tileType);
        }
        
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Quick Patterns", EditorStyles.boldLabel);
        
        if (GUILayout.Button("Create Border Pattern"))
        {
            CreateBorderPattern(tileMapManager);
        }
        
        if (GUILayout.Button("Create Cross Roads"))
        {
            CreateCrossRoads(tileMapManager);
        }
    }
    
    private void CreateBorderPattern(TileMapManager tileMapManager)
    {
        // Create a simple border pattern with mountains around the edges
        for (int x = 0; x < 10; x++)
        {
            for (int y = 0; y < 10; y++)
            {
                TileType tileType = TileType.Forest; // Default
                
                if (x == 0 || y == 0 || x == 9 || y == 9)
                {
                    tileType = TileType.Mountain; // Border
                }
                
                tileMapManager.CreateTileAt(x, y, tileType);
            }
        }
    }
    
    private void CreateCrossRoads(TileMapManager tileMapManager)
    {
        // Create a cross pattern with roads
        for (int x = 0; x < 10; x++)
        {
            for (int y = 0; y < 10; y++)
            {
                TileType tileType = TileType.Forest; // Default
                
                if (x == 5 || y == 5) // Center cross
                {
                    tileType = TileType.Road;
                }
                else if (x == 0 || y == 0 || x == 9 || y == 9)
                {
                    tileType = TileType.Mountain; // Border
                }
                
                tileMapManager.CreateTileAt(x, y, tileType);
            }
        }
    }
} 