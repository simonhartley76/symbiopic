using UnityEngine;

/// <summary>
/// Manages the tile map generation and management.
/// </summary>
public class TileMapManager : MonoBehaviour {
    [SerializeField] private GameObject tilePrefab; // Assign this in the inspector
    [SerializeField] private int gridWidth = 10;
    [SerializeField] private int gridHeight = 10;
    [SerializeField] private float tileSize = 1f;
    [SerializeField] private bool generateOnStart = false; // Disable automatic generation
    
    private Tile[,] tiles;

    private void Start()
    {
        if (generateOnStart)
        {
            GenerateTileMap(1); // Default to chapter 1 for now
        }
    }

    /// <summary>
    /// Manually create a simple ground tilemap with basic tiles
    /// </summary>
    public void CreateManualTilemap()
    {
        tiles = new Tile[gridWidth, gridHeight];
        
        // Clear any existing tiles
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }

        // Generate a simple ground tilemap
        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                Vector3 position = new Vector3(x * tileSize, y * tileSize, 0);
                GameObject tileObj = Instantiate(tilePrefab, position, Quaternion.identity, transform);
                tileObj.name = $"Tile_{x}_{y}";
                
                Tile tile = tileObj.GetComponent<Tile>();
                if (tile != null)
                {
                    // Create a simple pattern - mostly grass with some roads
                    if (x == 0 || y == 0 || x == gridWidth - 1 || y == gridHeight - 1)
                    {
                        tile.SetTileType(TileType.Mountain); // Border mountains
                    }
                    else if (x == gridWidth / 2 || y == gridHeight / 2)
                    {
                        tile.SetTileType(TileType.Road); // Central roads
                    }
                    else
                    {
                        tile.SetTileType(TileType.Forest); // Default to forest
                    }
                    
                    tiles[x, y] = tile;
                }
            }
        }
    }

    /// <summary>
    /// Create a specific tile at the given position
    /// </summary>
    public void CreateTileAt(int x, int y, TileType tileType)
    {
        if (x < 0 || x >= gridWidth || y < 0 || y >= gridHeight) return;
        
        Vector3 position = new Vector3(x * tileSize, y * tileSize, 0);
        GameObject tileObj = Instantiate(tilePrefab, position, Quaternion.identity, transform);
        tileObj.name = $"Tile_{x}_{y}";
        
        Tile tile = tileObj.GetComponent<Tile>();
        if (tile != null)
        {
            tile.SetTileType(tileType);
            tiles[x, y] = tile;
        }
    }

    public void GenerateTileMap(int chapter)
    {
        tiles = new Tile[gridWidth, gridHeight];
        
        // Clear any existing tiles
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }

        // Generate new tiles
        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                Vector3 position = new Vector3(x * tileSize, y * tileSize, 0);
                GameObject tileObj = Instantiate(tilePrefab, position, Quaternion.identity, transform);
                tileObj.name = $"Tile_{x}_{y}";
                
                Tile tile = tileObj.GetComponent<Tile>();
                if (tile != null)
                {
                    // Create an interesting pattern
                    if (x == 0 || y == 0 || x == gridWidth - 1 || y == gridHeight - 1)
                    {
                        tile.SetTileType(TileType.Mountain); // Use mountains as borders
                    }
                    else
                    {
                        // Randomly assign tile types
                        float random = Random.value;
                        if (random < 0.4f)
                        {
                            tile.SetTileType(TileType.Road);
                        }
                        else if (random < 0.7f)
                        {
                            tile.SetTileType(TileType.Forest);
                        }
                        else if (random < 0.85f)
                        {
                            tile.SetTileType(TileType.Ruins);
                        }
                        else
                        {
                            tile.SetTileType(TileType.SporeZone);
                        }
                    }
                    
                    tiles[x, y] = tile;
                }
            }
        }
    }
    
    public Tile GetTile(Vector2Int pos)
    {
        if (pos.x >= 0 && pos.x < gridWidth && pos.y >= 0 && pos.y < gridHeight)
        {
            return tiles[pos.x, pos.y];
        }
        return null;
    }
}
