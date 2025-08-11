namespace Photon.Pun {
  class PhotonView : UnityEngine.MonoBehaviour {
    public System.Byte Group;
    public System.Int32 prefixField;
    public Photon.Pun.ViewSynchronization Synchronization;
    public Photon.Pun.OwnershipOption OwnershipTransfer;
    public Photon.Pun.ObservableSearch observableSearch;
    public System.Collections.Generic.List<UnityEngine.Component> ObservedComponents;
    public System.Int32 sceneViewId;
    public System.Int32 InstantiationId;
    public System.Boolean isRuntimeInstantiated;
  }
}
