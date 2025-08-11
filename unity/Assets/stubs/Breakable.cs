  class Breakable : UnityEngine.MonoBehaviour {
    public System.Boolean breakOnCollision;
    public System.Single minBreakVelocity;
    public System.Collections.Generic.List<UnityEngine.GameObject> instantiateOnBreak;
    public System.Collections.Generic.List<SFX_Instance> breakSFX;
    public System.Collections.Generic.List<UnityEngine.GameObject> instantiateNonItemOnBreak;
    public System.Collections.Generic.List<UnityEngine.Transform> instantiatePoints;
    public System.Boolean spawnsItemsKinematic;
    public System.Boolean playAnimationOnInstantiatedObject;
    public System.String animString;
    public System.Boolean ragdollCharacterOnBreak;
    public System.Single pushForce;
    public System.Single wholeBodyPushForce;
  }
