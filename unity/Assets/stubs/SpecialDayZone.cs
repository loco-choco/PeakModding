  class SpecialDayZone : UnityEngine.MonoBehaviour {
    public System.Boolean overrideSun;
    public System.Single daylLightIntensity;
    public System.Single nightLightIntensity;
    public UnityEngine.Color specialSunColor;
    public System.Boolean useCustomSun;
    public UnityEngine.Light specialLight;
    public System.Boolean useCustomColorVals;
    public UnityEngine.Color specialTopColor;
    public UnityEngine.Color specialMidColor;
    public UnityEngine.Color specialBottomColor;
    public ShaderVal[] globalShaderVals;
    public System.Boolean overrideFog;
    public System.Single fogDensity;
    public UnityEngine.Bounds bounds;
    public UnityEngine.Bounds outerBounds;
    public System.Single blendSize;
    public System.Boolean inBounds;
  }
