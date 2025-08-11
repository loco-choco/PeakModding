  class PassportManager : MenuWindow {
    public UnityEngine.Animator anim;
    public UnityEngine.GameObject uiObject;
    public PassportTab[] tabs;
    public Type activeType;
    public PassportButton[] buttons;
    public PlayerCustomizationDummy dummy;
    public UnityEngine.Camera dummyCamera;
    public TMPro.TextMeshProUGUI nameText;
    public TMPro.TextMeshProUGUI passportNumberText;
    public UnityEngine.Color inactiveBorderColor;
    public UnityEngine.Color activeBorderColor;
    public System.Boolean testUnlockAll;
    public SFX_Instance camIn;
    public SFX_Instance camOut;
    public PassportManager instance;
  }
