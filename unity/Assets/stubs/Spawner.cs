  class Spawner : Photon.Pun.MonoBehaviourPunCallbacks {
    public SpawnMode spawnMode;
    public SpawnPointMode spawnPointMode;
    public System.Single baseSpawnChance;
    public UnityEngine.GameObject spawnedObjectPrefab;
    public SpawnList spawns;
    public SpawnPool spawnPool;
    public System.Boolean canRepeatSpawns;
    public System.Collections.Generic.List<UnityEngine.Transform> spawnSpots;
    public System.Collections.Generic.List<WeightedSpawnPointEntry> weightedSpawnSpots;
    public UnityEngine.Transform spawnUpTowardsTarget;
    public System.Boolean spawnAwayFromUpTarget;
    public System.Boolean centerItemsVisually;
    public System.Boolean spawnOnStart;
    public System.Collections.Generic.List<HeightBasedSpawnListEntry> heightBasedSpawnPools;
  }
