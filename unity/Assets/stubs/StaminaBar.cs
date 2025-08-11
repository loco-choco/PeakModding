  class StaminaBar : UnityEngine.MonoBehaviour {
    public UnityEngine.UI.Image backing;
    public UnityEngine.RectTransform fullBar;
    public UnityEngine.RectTransform staminaBar;
    public UnityEngine.UI.Image staminaGlow;
    public UnityEngine.UI.Image extraStaminaGlow;
    public UnityEngine.RectTransform maxStaminaBar;
    public UnityEngine.RectTransform staminaBarOutline;
    public UnityEngine.RectTransform staminaBarOutlineOverflowBar;
    public UnityEngine.RectTransform extraBar;
    public UnityEngine.RectTransform extraBarStamina;
    public UnityEngine.RectTransform extraBarOutline;
    public UnityEngine.UI.Image rainbowStamina;
    public BarAffliction[] afflictions;
    public System.Single staminaBarOffset;
    public System.Single minAfflictionWidth;
    public System.Single minStaminaBarWidth;
    public TMPro.TextMeshProUGUI moraleBoostText;
    public UnityEngine.Animator moraleBoostAnimator;
    public UnityEngine.Color defaultBackingColor;
    public UnityEngine.Color outOfStaminaBackingColor;
    public SFX_Instance noStaminaSFX;
  }
