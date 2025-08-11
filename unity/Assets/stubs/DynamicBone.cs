  class DynamicBone : UnityEngine.MonoBehaviour {
    public UnityEngine.Transform m_Root;
    public System.Single m_UpdateRate;
    public UpdateMode m_UpdateMode;
    public System.Single m_Damping;
    public UnityEngine.AnimationCurve m_DampingDistrib;
    public System.Single m_Elasticity;
    public UnityEngine.AnimationCurve m_ElasticityDistrib;
    public System.Single m_Stiffness;
    public UnityEngine.AnimationCurve m_StiffnessDistrib;
    public System.Single m_Inert;
    public UnityEngine.AnimationCurve m_InertDistrib;
    public System.Single m_Friction;
    public UnityEngine.AnimationCurve m_FrictionDistrib;
    public System.Single m_Radius;
    public UnityEngine.AnimationCurve m_RadiusDistrib;
    public System.Single m_EndLength;
    public UnityEngine.Vector3 m_EndOffset;
    public UnityEngine.Vector3 m_Gravity;
    public UnityEngine.Vector3 m_Force;
    public System.Collections.Generic.List<DynamicBoneColliderBase> m_Colliders;
    public System.Collections.Generic.List<UnityEngine.Transform> m_Exclusions;
    public FreezeAxis m_FreezeAxis;
    public System.Boolean m_DistantDisable;
    public UnityEngine.Transform m_ReferenceObject;
    public System.Single m_DistanceToObject;
  }
