  class SFX_PlayOneShot : UnityEngine.MonoBehaviour {
    public System.Action beforePlayAction;
    public System.Action afterPlayAction;
    public System.Boolean playOnStart;
    public System.Boolean playOnEnable;
    public System.Boolean followTransform;
    public SFX_Instance sfx;
    public SFX_Instance[] sfxs;
  }
