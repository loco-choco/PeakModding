  class CharacterRagdoll : UnityEngine.MonoBehaviour {
    public System.Single massMultiplier;
    public System.Collections.Generic.List<Bodypart> partList;
    public System.Collections.Generic.Dictionary<BodypartType, Bodypart> partDict;
    public UnityEngine.PhysicsMaterial slipperyMat;
    public UnityEngine.PhysicsMaterial normalMat;
  }
