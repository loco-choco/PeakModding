  class PlayerGhost : UnityEngine.MonoBehaviour {
    public Character m_target;
    public Character m_owner;
    public Photon.Pun.PhotonView m_view;
    public UnityEngine.Renderer[] PlayerRenderers;
    public UnityEngine.Renderer[] EyeRenderers;
    public UnityEngine.Renderer mouthRenderer;
    public UnityEngine.Renderer accessoryRenderer;
    public AnimatedMouth animatedMouth;
  }
