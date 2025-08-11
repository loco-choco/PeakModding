  class Character : Photon.Pun.MonoBehaviourPun {
    public System.Boolean isBot;
    public CharacterInput input;
    public CharacterData data;
    public CharacterRefs refs;
    public SFX_Instance[] poofSFX;
    public System.Action UnPassOutAction;
    public System.Action<System.Single> landAction;
    public System.Action startJumpAction;
    public System.Action jumpAction;
    public System.Action<UnityEngine.Vector3, System.Single> dragTowardsAction;
    public System.Action reviveAction;
    public System.Action<System.String, System.Single> illegalStatusAction;
    public Character localCharacter;
    public System.Collections.Generic.List<Character> AllCharacters;
  }
