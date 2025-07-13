using UnityEngine;

/// <summary>
/// Manages the player's movement on the map, including movement logic and tile interaction.
/// </summary>
public class PlayerMovement : MonoBehaviour {
    public void MoveToTile(Tile targetTile)
    {
        // TODO: Implement movement logic
        Debug.Log($"Moving to tile at position {targetTile.transform.position}");
    }
    
    public bool CanReach(Tile tile)
    {
        // TODO: Implement reachability check
        return true;
    }
}
