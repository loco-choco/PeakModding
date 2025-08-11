  class CharacterItems : Photon.Pun.MonoBehaviourPunCallbacks {
    public SFX_Instance cookSfx;
    public System.Single holdForce;
    public System.Single holdTorque;
    public System.Single throwChargeTime;
    public System.Single minThrowForce;
    public System.Single maxThrowForce;
    public System.Single delayBeforeThrowCharge;
    public System.Byte currentSelectedSlot;
    public System.Byte lastSelectedSlot;
    public System.Single lastEquippedSlotTime;
    public System.Single throwChargeLevel;
    public System.Action onSlotEquipped;
    public System.Int32 MAX_SLOT;
  }
