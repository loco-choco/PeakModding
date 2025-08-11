  class Campfire : UnityEngine.MonoBehaviour {
    public Segment advanceToSegment;
    public FireState state;
    public UnityEngine.GameObject enableWhenLit;
    public UnityEngine.GameObject disableWhenLit;
    public System.Single burnsFor;
    public System.Single cookTime;
    public UnityEngine.Transform logRoot;
    public System.Int32 requiredFireWoods;
    public UnityEngine.Vector2 endSize;
    public System.Single endRot;
    public System.Single beenBurningFor;
    public UnityEngine.ParticleSystem fireParticles;
    public UnityEngine.ParticleSystem smokeParticlesOff;
    public UnityEngine.ParticleSystem smokeParticlesLit;
    public System.Single moraleBoostRadius;
    public System.Single moraleBoostBaseline;
    public System.Single moraleBoostPerAdditionalScout;
    public System.Single injuryReduction;
    public SFX_Instance[] fireStart;
    public SFX_Instance[] extinguish;
    public SFX_Instance[] moraleBoost;
    public UnityEngine.AudioSource loop;
    public System.Boolean isPyre;
    public System.String nameOverride;
  }
