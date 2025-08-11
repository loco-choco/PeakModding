  class OrbFogHandler : Zorro.Core.Singleton<OrbFogHandler> {
    public System.Single speed;
    public System.Single maxWaitTime;
    public System.Single currentWaitTime;
    public System.Boolean hasArrived;
    public System.Boolean isMoving;
    public System.Single currentSize;
    public System.Single currentStartHeight;
    public System.Single currentStartForward;
    public System.Single dispelFogAmount;
    public UnityEngine.AnimationCurve fogRevealCurve;
    public UnityEngine.AnimationCurve fogFadeCurve;
    public System.Single currentCloseFog;
  }
