namespace Photon.Chat.Demo {
  class ChatGui : UnityEngine.MonoBehaviour {
    public System.String[] ChannelsToJoinOnConnect;
    public System.String[] FriendsList;
    public System.Int32 HistoryLengthToFetch;
    public Photon.Chat.ChatClient chatClient;
    public UnityEngine.GameObject missingAppIdErrorPanel;
    public UnityEngine.GameObject ConnectingLabel;
    public UnityEngine.RectTransform ChatPanel;
    public UnityEngine.GameObject UserIdFormPanel;
    public UnityEngine.UI.InputField InputFieldChat;
    public UnityEngine.UI.Text CurrentChannelText;
    public UnityEngine.UI.Toggle ChannelToggleToInstantiate;
    public UnityEngine.GameObject FriendListUiItemtoInstantiate;
    public System.Boolean ShowState;
    public UnityEngine.GameObject Title;
    public UnityEngine.UI.Text StateText;
    public UnityEngine.UI.Text UserIdText;
    public System.Int32 TestLength;
  }
}
