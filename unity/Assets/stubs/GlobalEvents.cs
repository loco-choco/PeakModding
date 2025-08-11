  class GlobalEvents {
    public System.Action<Item, Character> OnItemRequested;
    public System.Action<Item, Character> OnItemConsumed;
    public System.Action<RespawnChest, Character> OnRespawnChestOpened;
    public System.Action<Luggage, Character> OnLuggageOpened;
    public System.Action OnLocalCharacterWonRun;
    public System.Action OnSomeoneWonRun;
    public System.Action<Character> OnCharacterPassedOut;
    public System.Action OnRunEnded;
    public System.Action<Item> OnBugleTooted;
    public System.Action<Character> OnCharacterSpawned;
    public System.Action<Character> OnCharacterOwnerDisconnected;
    public System.Action OnCharacterAudioLevelsUpdated;
    public System.Action<Photon.Realtime.Player> OnPlayerConnected;
    public System.Action<Photon.Realtime.Player> OnPlayerDisconnected;
  }
