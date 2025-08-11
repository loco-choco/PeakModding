  class CollisionModifier : UnityEngine.MonoBehaviour {
    public System.Boolean applyEffects;
    public STATUSTYPE statusType;
    public System.Single damage;
    public System.Single cooldown;
    public System.Single knockback;
    public System.Single knockbackTowardsFwdVector;
    public System.Collections.Generic.List<CollisionMod> additionalMods;
    public System.Action<Character, CollisionModifier, UnityEngine.Collision, Bodypart> onCollide;
    public System.Boolean useBounceCoroutine;
    public System.Boolean standable;
  }
