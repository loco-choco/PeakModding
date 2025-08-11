  class Rope : Photon.Pun.MonoBehaviourPunCallbacks {
    public System.Single spacing;
    public System.Single climberGravity;
    public System.Single slurpTime;
    public System.Boolean antigrav;
    public System.Boolean isHelicopterRope;
    public UnityEngine.GameObject ropeSegmentPrefab;
    public UnityEngine.GameObject remoteSegmentPrefab;
    public ATTACHMENT attachmenState;
    public System.Boolean isClimbable;
    public Photon.Pun.PhotonView view;
    public System.Collections.Generic.List<Character> charactersClimbing;
    public RopeClimbingAPI climbingAPI;
    public System.Boolean creatorLeft;
  }
