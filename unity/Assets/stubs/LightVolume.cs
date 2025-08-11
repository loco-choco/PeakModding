  class LightVolume : UnityEngine.MonoBehaviour {
    public System.Boolean showVolumeGizmos;
    public System.Single brightness;
    public System.Single ambienceStrength;
    public System.Single ambienceMin;
    public UnityEngine.Color skyColor;
    public UnityEngine.Vector3Int gridRes;
    public UnityEngine.Vector3 gridOffset;
    public System.Int32 rayCount;
    public System.Single raySpacing;
    public UnityEngine.LayerMask occluderMask;
    public System.Int32 blurRadius;
    public UnityEngine.GameObject sceneParent;
    public UnityEngine.ComputeShader computeShader;
    public UnityEngine.Rendering.RayTracingShader rayTracingShader;
    public UnityEngine.Texture3D lightMap;
    public System.Collections.Generic.List<BakedVolumeLight> allLightsFound;
    public System.Collections.Generic.List<UnityEngine.MeshRenderer> allMeshRenderersFound;
  }
