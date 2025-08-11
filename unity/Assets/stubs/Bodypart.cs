  class Bodypart : UnityEngine.MonoBehaviour {
    public BodypartType partType;
    public FrictionType frictionType;
    public UnityEngine.Vector3 forcesToAdd;
    public System.Action<UnityEngine.Collision> collisionEnterAction;
    public System.Action<UnityEngine.Collision> collisionStayAction;
  }
