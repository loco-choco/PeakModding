namespace ExitGames.Client.Photon {
  class PhotonPeer {
    public System.Int32 WarningSize;
    public System.Int32 CommandLogSize;
    public ExitGames.Client.Photon.TargetFrameworks TargetFramework;
    public System.Boolean RemoveAppIdFromWebSocketPath;
    public System.Byte ClientSdkId;
    public System.Collections.Generic.Dictionary<ExitGames.Client.Photon.ConnectionProtocol, System.Type> SocketImplementationConfig;
    public ExitGames.Client.Photon.DebugLevel DebugOut;
    public System.Boolean SendInCreationOrder;
    public System.Int32 SendWindowSize;
    public ExitGames.Client.Photon.ITrafficRecorder TrafficRecorder;
    public System.Byte ChannelCount;
    public System.Boolean EnableEncryptedFlag;
    public System.Int32 SentCountAllowance;
    public System.Int32 InitialResendTimeMax;
    public System.Int32 TimePingInterval;
    public System.Boolean PingUsedAsInit;
    public System.Boolean NoNativeCallbacks;
    public System.Boolean NativeSocketLibAvailable;
    public System.Boolean NativePayloadEncryptionLibAvailable;
    public System.Boolean NativeDatagramEncryptionLibAvailable;
    public System.Int32 OutgoingStreamBufferSize;
    public System.Boolean AsyncKeyExchange;
    public System.Boolean NativeDatagramEncrypt;
    public System.Boolean NoSocket;
    public System.Boolean DebugBuild;
    public System.Int32 NativeEncryptorApiVersion;
  }
}
