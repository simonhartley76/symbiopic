using UnityEngine;

namespace Cards
{
    [System.Serializable]
    public class FungusData
    {
        [Header("Basic Info")]
        public string modName;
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
    }
} 