  class Bot : UnityEngine.MonoBehaviour {
    public UnityEngine.Vector3 targetPos_Set;
    public UnityEngine.Vector3 navigationDirection_read;
    public System.Boolean targetIsReachable;
    public System.Single remainingNavDistance;
    public System.Single timeSincePatrolEnded;
    public System.Single timeWithTarget;
    public System.Single timeWithoutTarget;
    public Navigator navigator;
    public UnityEngine.Transform centerTransform;
    public System.Single timeSinceSawTarget;
    public System.Single timeSprinting;
  }
