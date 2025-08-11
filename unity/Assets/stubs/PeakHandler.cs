  class PeakHandler : Zorro.Core.Singleton<PeakHandler> {
    public System.Boolean summonedHelicopter;
    public UnityEngine.GameObject peakSequence;
    public UnityEngine.GameObject endCutscene;
    public UnityEngine.Animator endCutsceneAnimator;
    public System.Single secondsUntilEndscreen;
    public CustomizationRefs firstCutsceneScout;
    public CustomizationRefs[] cutsceneScoutRefs;
    public EndCutsceneScoutHelper[] cutsceneScoutAnims;
    public System.Boolean isPlayingCinematic;
  }
