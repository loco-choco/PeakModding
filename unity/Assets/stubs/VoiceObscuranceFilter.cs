  class VoiceObscuranceFilter : UnityEngine.MonoBehaviour {
    public UnityEngine.LayerMask layer;
    public UnityEngine.Transform head;
    public UnityEngine.AudioLowPassFilter lowPass;
    public UnityEngine.AudioReverbFilter reverb;
    public UnityEngine.AudioEchoFilter echo;
    public System.Single reverbAddition;
  }
