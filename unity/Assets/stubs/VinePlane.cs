  class VinePlane : UnityEngine.MonoBehaviour {
    public UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer;
    public UnityEngine.SkinnedMeshRenderer skinnedMeshRendererLeaves;
    public UnityEngine.MeshCollider meshCollider;
    public UnityEngine.Transform bonesParent;
    public System.Single raycastStartLength;
    public System.Single raycastEndLength;
    public UnityEngine.LayerMask mask;
    public System.Single distanceToCorner;
    public UnityEngine.Transform centerBone;
    public UnityEngine.Material vineMatNormal;
    public UnityEngine.Material vineMatPoison;
    public UnityEngine.Material vineMatThorns;
    public UnityEngine.Material editingMaterial;
    public VineType vineType;
    public System.Single lift;
    public System.Single planeLiftAmount;
    public System.Single planeLiftPow;
    public System.Boolean liveEdit;
    public System.Collections.Generic.List<UnityEngine.Vector3> defaultPositions;
    public System.Collections.Generic.List<UnityEngine.Quaternion> defaultRotations;
  }
