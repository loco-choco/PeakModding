  class BeeSwarm : Photon.Pun.MonoBehaviourPun {
    public System.Int32 beehiveID;
    public Beehive beehive;
    public Character currentAggroCharacter;
    public System.Single defaultAggroDistance;
    public System.Single hiveAggroDistance;
    public System.Single deAggroDistance;
    public System.Single maxHiveDistance;
    public System.Single movementForce;
    public System.Single movementForceAngry;
    public System.Single beesAngerTimeHiveStolen;
    public System.Single beesAngerTimeHiveDestroyed;
    public System.Single beesDispersalTime;
    public System.Single poisonOverTime;
    public System.Single poisonOverTimeAngry;
    public StatusField stingerField;
    public UnityEngine.ParticleSystem beeParticles;
    public UnityEngine.ParticleSystemForceField beeForceField;
    public System.Boolean beesAngry;
    public UnityEngine.AudioSource beeIdleLoop;
    public UnityEngine.AudioSource beeAngryLoop;
  }
