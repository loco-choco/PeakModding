  class AudioLevelSlider : UnityEngine.MonoBehaviour {
    public TMPro.TextMeshProUGUI playerName;
    public TMPro.TextMeshProUGUI percent;
    public Photon.Realtime.Player player;
    public UnityEngine.UI.Slider slider;
    public UnityEngine.UI.Image bar;
    public UnityEngine.Gradient barGradient;
    public UnityEngine.Sprite[] audioSprites;
    public UnityEngine.Sprite mutedAudioSprite;
    public UnityEngine.UI.Image icon;
  }
