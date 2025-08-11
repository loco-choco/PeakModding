  class RopeShooter : ItemComponent {
    public UnityEngine.ParticleSystem gunshotVFX;
    public UnityEngine.ParticleSystem fumesVFX;
    public System.Boolean cantReFire;
    public UnityEngine.Transform spawnPoint;
    public System.Single length;
    public UnityEngine.GameObject ropeAnchorWithRopePref;
    public UnityEngine.GameObject hideOnFire;
    public System.Single screenshakeIntensity;
    public System.Int32 startAmmo;
    public SFX_Instance[] shotSound;
    public SFX_Instance[] emptySound;
    public System.Single maxLength;
  }
