  class PropSpawner : LevelGenStep {
    public UnityEngine.Vector2 area;
    public UnityEngine.Vector3 rayDirectionOffset;
    public System.Single rayLength;
    public System.Boolean raycastPosition;
    public System.Int32 nrOfSpawns;
    public System.Single chanceToUseSpawner;
    public UnityEngine.GameObject[] props;
    public System.Boolean syncTransforms;
    public LayerType layerType;
    public System.Collections.Generic.List<PropSpawnerMod> modifiers;
    public System.Collections.Generic.List<PropSpawnerConstraint> constraints;
    public System.Collections.Generic.List<PropSpawnerConstraintPost> postConstraints;
  }
