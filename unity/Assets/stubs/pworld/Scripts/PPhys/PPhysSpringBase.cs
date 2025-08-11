namespace pworld.Scripts.PPhys {
  class PPhysSpringBase : UnityEngine.MonoBehaviour {
    public System.Single damp;
    public System.Single spring;
    public System.Single ropeLength;
    public System.Single maxStepSize;
    public System.Single sleepTime;
    public System.Boolean SetTargetOnAwake;
    public System.Action OnExitIdle;
    public System.Action OnIdle;
    public System.Boolean useSleeping;
    public pworld.Scripts.PPhys.ITimeSource timeSource;
  }
}
