  class AnimatedMouth : UnityEngine.MonoBehaviour {
    public UnityEngine.AnimationCurve decibelToAmountCurve;
    public System.Boolean isSpeaking;
    public UnityEngine.AudioSource audioSource;
    public UnityEngine.Vector2 BandPassFilter;
    public System.Single volume;
    public System.Single amplitudePeakLimiter;
    public System.Single minAmplitudeThreshold;
    public System.Single amplitudeHighestDecay;
    public System.Single amplitudeSmoothing;
    public System.Single talkThreshold;
    public System.Single amplitudeMult;
    public System.Int32 amplitudeIndex;
    public UnityEngine.Texture2D[] mouthTextures;
    public UnityEngine.Renderer mouthRenderer;
    public Character character;
    public System.Boolean isGhost;
  }
