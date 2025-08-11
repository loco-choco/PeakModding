  class BreakableBridge : OnNetworkStart {
    public SFX_Instance[] breakSfx;
    public System.Single breakPoint;
    public System.Single breakChance;
    public UnityEngine.Vector3 axisMul;
    public System.Single shakeScale;
    public System.Single fallTime;
    public System.Single amount;
    public System.Single startShakeDistance;
    public System.Single startShakeAmount;
    public System.Single climbingScreenShake;
    public System.Single screenShakeTickTime;
    public System.Boolean debug;
    public System.Boolean isShaking;
    public System.Single localTouchStamp;
    public System.Int32 holdsPeople;
    public System.Int32 peopleOnBridge;
    public UnityEngine.Transform fullMesh;
    public UnityEngine.ParticleSystem breakParticles;
  }
