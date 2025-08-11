  class Interaction : UnityEngine.MonoBehaviour {
    public System.Single distance;
    public System.Single area;
    public System.Single maxCharacterInteractAngle;
    public IInteractible currentHovered;
    public IInteractibleConstant currentHeldInteractible;
    public System.Single currentConstantInteractableTime;
    public UnityEngine.RaycastHit[] sphereCastResults;
    public System.Boolean readyToInteract;
    public System.Boolean readyToReleaseInteract;
    public Interaction instance;
  }
