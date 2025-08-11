  class RockSpawnerGD : UnityEngine.MonoBehaviour {
    public UnityEngine.Vector2 colliderScale;
    public SpawnObject[] objectsToSpawn;
    public System.Collections.Generic.List<UnityEngine.GameObject> spawnedObjects;
    public System.Collections.Generic.List<SpawnObject> deck;
    public UnityEngine.Vector2 castShape;
    public UnityEngine.BoxCollider shape;
    public System.Single yBias;
    public System.Int32 layerCount;
  }
