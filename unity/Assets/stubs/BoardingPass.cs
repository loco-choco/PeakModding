  class BoardingPass : MenuWindow {
    public TMPro.TMP_Text playerName;
    public TMPro.TMP_Text ascentTitle;
    public TMPro.TMP_Text ascentDesc;
    public UnityEngine.GameObject reward;
    public UnityEngine.UI.Image rewardImage;
    public TMPro.TextMeshProUGUI rewardText;
    public UnityEngine.UI.Image[] players;
    public AirportCheckInKiosk kiosk;
    public UnityEngine.UI.Button incrementAscentButton;
    public UnityEngine.UI.Button decrementAscentButton;
    public UnityEngine.UI.Button startGameButton;
    public UnityEngine.UI.Button closeButton;
    public AscentData ascentData;
    public UnityEngine.CanvasGroup canvasGroup;
  }
