  class BeachSpawner : UnityEngine.MonoBehaviour {
    public UnityEngine.GameObject[] palmTrees;
    public System.Single radius;
    public UnityEngine.Vector2Int treeSpawnRange;
    public System.Collections.Generic.List<UnityEngine.GameObject> spawned;
    public UnityEngine.Transform treeParent;
    public UnityEngine.LayerMask layerMask;
  }
