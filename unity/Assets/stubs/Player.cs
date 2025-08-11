  class Player : Photon.Pun.MonoBehaviourPunCallbacks {
    public ItemSlot[] itemSlots;
    public ItemSlot tempFullSlot;
    public BackpackSlot backpackSlot;
    public System.Action<System.Int32> hotbarSelectionChanged;
    public System.Action<ItemSlot[]> itemsChangedAction;
    public System.Boolean hasClosedEndScreen;
    public System.Boolean doneWithCutscene;
    public Player localPlayer;
    public System.Int32 BACKPACKSLOTINDEX;
  }
