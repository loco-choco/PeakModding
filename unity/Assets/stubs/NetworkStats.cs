  class NetworkStats : Zorro.Core.Singleton<NetworkStats> {
    public System.Int64 m_bytesReceivedLastSecond;
    public System.Int64 m_lastRecievedDelta;
    public System.Int64 m_bytesSentLastSecond;
    public System.Int64 m_lastSentDelta;
  }
