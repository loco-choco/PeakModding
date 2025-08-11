  class TrackableNetworkObject : ItemComponent {
    public System.Int32 instanceID;
    public TrackNetworkedObject currentTracker;
    public System.Collections.Generic.List<TrackableNetworkObject> ALL_TRACKABLES;
    public System.Action<System.Int32> OnTrackableObjectCreated;
  }
