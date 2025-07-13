using UnityEngine;

/// <summary>
/// Represents a tile on the map, including its type, energy cost, and encounter details.
/// </summary>
public class Tile : MonoBehaviour {
    public TileType tileType;
    public bool hasEncounter;
    public int energyCost;

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        UpdateVisuals();
    }

    public void SetTileType(TileType type)
    {
        tileType = type;
        UpdateVisuals();
    }

    private void UpdateVisuals()
    {
        if (spriteRenderer == null) return;

        // Set different colors based on tile type
        switch (tileType)
        {
            case TileType.Road:
                spriteRenderer.color = Color.gray;
                break;
            case TileType.Forest:
                spriteRenderer.color = Color.green;
                break;
            case TileType.Ruins:
                spriteRenderer.color = Color.yellow;
                break;
            case TileType.Mountain:
                spriteRenderer.color = Color.red;
                break;
            case TileType.SporeZone:
                spriteRenderer.color = Color.magenta;
                break;
            default:
                spriteRenderer.color = Color.white;
                break;
        }
    }
}
