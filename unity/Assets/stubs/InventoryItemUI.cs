  class InventoryItemUI : UnityEngine.MonoBehaviour {
    public UnityEngine.RectTransform rectTransform;
    public UnityEngine.UI.RawImage icon;
    public UnityEngine.UI.Image fill;
    public UnityEngine.UI.Image selectedSlotIcon;
    public UnityEngine.Texture defaultIcon;
    public TMPro.TextMeshProUGUI nameText;
    public System.Boolean isBackpack;
    public UnityEngine.GameObject backpackFilledSlotsObject;
    public TMPro.TextMeshProUGUI backpackFilledSlotsAmountText;
    public UnityEngine.GameObject fuelBar;
    public UnityEngine.UI.Image fuelBarFill;
    public UnityEngine.Texture backpackIcon;
    public UnityEngine.Texture carryingIcon;
    public ItemInstanceData _itemData;
    public System.Boolean isTemporarySlot;
  }
