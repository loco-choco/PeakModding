namespace ExitGames.Demos.DemoPunVoice {
  class CharacterInstantiation : Photon.Pun.MonoBehaviourPunCallbacks {
    public UnityEngine.Transform SpawnPosition;
    public System.Single PositionOffset;
    public UnityEngine.GameObject[] PrefabsToInstantiate;
    public System.Collections.Generic.List<UnityEngine.Transform> SpawnPoints;
    public System.Boolean AutoSpawn;
    public System.Boolean UseRandomOffset;
    public ExitGames.Demos.DemoPunVoice.SpawnSequence Sequence;
  }
}
