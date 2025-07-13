using UnityEngine;

/// <summary>
/// Manages the encounter system, including triggering fights, resolving fights, and triggering events.
/// </summary>
public class EncounterManager : MonoBehaviour {
    public void TriggerFight(int difficulty)
    {
        // TODO: Implement fight triggering
        Debug.Log($"Triggering fight with difficulty {difficulty}");
    }
    
    public bool ResolveFight(CardRuntime card)
    {
        // TODO: Implement fight resolution
        Debug.Log($"Playing card {card.baseData.cardName} against encounter");
        return true;
    }
    
    public void TriggerEvent(Tile tile)
    {
        // TODO: Implement event triggering
        Debug.Log($"Triggering event on tile at {tile.transform.position}");
    }
}
