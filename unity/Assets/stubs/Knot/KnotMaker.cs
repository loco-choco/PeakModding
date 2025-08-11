namespace Knot {
  class KnotMaker : UnityEngine.MonoBehaviour {
    public Knot.TiedKnotVisualizer visualizer;
    public TMPro.TextMeshProUGUI scoreText;
    public System.Single score;
    public System.Single minKnotSpacing;
    public System.Int32 maxPartJumpAllowed;
    public System.Single width;
    public System.Boolean grabbedRope;
  }
}
