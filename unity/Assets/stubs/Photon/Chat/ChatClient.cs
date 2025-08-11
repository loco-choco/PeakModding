namespace Photon.Chat {
  class ChatClient {
    public System.String ProxyServerAddress;
    public System.Int32 MessageLimit;
    public System.Int32 PrivateChatHistoryLength;
    //public System.Collections.Generic.Dictionary<System.String, Photon.Chat.ChatChannel> PublicChannels;
    //public System.Collections.Generic.Dictionary<System.String, Photon.Chat.ChatChannel> PrivateChannels;
    public Photon.Chat.ChatPeer chatPeer;
    public System.Int32 DefaultMaxSubscribers;
  }
}
