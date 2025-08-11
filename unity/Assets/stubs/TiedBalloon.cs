  class TiedBalloon : UnityEngine.MonoBehaviour {
    public Photon.Pun.PhotonView photonView;
    public UnityEngine.LineRenderer lr;
    public UnityEngine.Transform anchor;
    public UnityEngine.Transform start;
    public UnityEngine.Transform end;
    public UnityEngine.Rigidbody rb;
    public UnityEngine.MeshRenderer balloonRenderer;
    public UnityEngine.Material[] balloonMaterials;
    public System.Single floatForce;
    public System.Single popHeight;
  }
