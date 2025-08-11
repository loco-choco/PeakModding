  class ArrowShooter : Photon.Pun.MonoBehaviourPunCallbacks {
    public System.Int32 damagePips;
    public System.Single force;
    public System.Single range;
    public System.Single castRadius;
    public System.Single movementThreshold;
    public System.Single movementCooldown;
    public Arrow arrowPrefab;
    public System.Collections.Generic.List<Arrow> arrows;
    public System.Int32 maxArrows;
    public System.Single reloadTime;
    public UnityEngine.Transform target;
    public Character targetCharacter;
    public UnityEngine.ParticleSystem trailParticles;
    public UnityEngine.ParticleSystem firedParticles;
    public UnityEngine.ParticleSystem emptyParticles;
    public System.Boolean empty;
  }
