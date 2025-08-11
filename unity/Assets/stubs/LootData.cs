  class LootData : UnityEngine.MonoBehaviour {
    public Rarity Rarity;
    public SpawnPool spawnLocations;
    public System.Collections.Generic.List<ItemRarityOverride> rarityOverrides;
    public System.Boolean banInSolo;
    public System.Collections.Generic.Dictionary<SpawnPool, System.Collections.Generic.Dictionary<System.UInt16, System.Int32>> AllSpawnWeightData;
    public System.Collections.Generic.Dictionary<Rarity, System.Int32> RarityWeights;
  }
