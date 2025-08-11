  class ClimbModifierSurface : UnityEngine.MonoBehaviour {
    public System.Boolean onlySlideDown;
    public System.Single speedMultiplier;
    public System.Single staminaUsageMultiplier;
    public System.Boolean applyStatus;
    public STATUSTYPE statusType;
    public System.Single statusAmount;
    public System.Single statusCooldown;
    public System.Boolean staticClimbCost;
    public System.Action<Character> onClimbAction;
  }
