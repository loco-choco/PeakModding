  class RigPart {
    public System.Boolean justCreated;
    public BodypartType partType;
    public System.Single mass;
    public System.Single spring;
    public UnityEngine.Transform transform;
    public System.Collections.Generic.List<RigCreatorColliderData> colliders;
    public RigCreatorRigidbody rigHandler;
    public UnityEngine.Rigidbody rig;
    public UnityEngine.ConfigurableJoint joint;
    public RigCreatorJoint jointHandler;
  }
