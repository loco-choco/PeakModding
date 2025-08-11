  class StatusField : UnityEngine.MonoBehaviour {
    public STATUSTYPE statusType;
    public System.Single statusAmountPerSecond;
    public System.Single statusAmountOnEntry;
    public System.Single radius;
    public System.Single entryCooldown;
    public System.Boolean doNotApplyIfStatusesMaxed;
    public System.Collections.Generic.List<StatusFieldStatus> additionalStatuses;
  }
