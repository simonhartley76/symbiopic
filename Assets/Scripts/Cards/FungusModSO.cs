using UnityEngine;
using Cards;

[CreateAssetMenu(fileName = "New Fungus Mod", menuName = "Cards/Fungus Modification")]
public class FungusModSO : ScriptableObject
{
    [Header("Basic Info")]
    public string modName;
    [TextArea(3, 5)]
    public string description;
    public Sprite icon;
    public FungusModType modType;

    [Header("Modification Values")]
    public float energyCostModifier = 1f;
    public float powerModifier = 1f;
    public float healingModifier = 1f;

    [Header("Duration")]
    public bool isPermanent;
    public int duration = 1;

    [Header("Visual Effects")]
    public GameObject modEffectPrefab;
    public AudioClip modSound;

    public FungusData ToFungusData()
    {
        return new FungusData
        {
            modName = this.modName,
            description = this.description,
            icon = this.icon,
            modType = this.modType,
            energyCostModifier = this.energyCostModifier,
            powerModifier = this.powerModifier,
            healingModifier = this.healingModifier,
            isPermanent = this.isPermanent,
            duration = this.duration,
            modEffectPrefab = this.modEffectPrefab,
            modSound = this.modSound
        };
    }
} 