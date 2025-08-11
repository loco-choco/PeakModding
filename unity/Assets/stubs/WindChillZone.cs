  class WindChillZone : UnityEngine.MonoBehaviour {
    public UnityEngine.Vector2 windTimeRangeOn;
    public UnityEngine.Vector2 windTimeRangeOff;
    public System.Single lightVolumeSampleThreshold_lower;
    public System.Single lightVolumeSampleThreshold_margin;
    public UnityEngine.Bounds windZoneBounds;
    public System.Single windChillPerSecond;
    public System.Single windForce;
    public System.Boolean characterInsideBounds;
    public System.Boolean windActive;
    public System.Single windPlayerFactor;
    public System.Boolean setSlippy;
  }
