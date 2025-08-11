namespace Zorro.UI {
  class UIPageHandler : UnityEngine.MonoBehaviour {
    public Zorro.UI.UIPage currentPage;
    public System.Action<Zorro.UI.UIPage> onPageTransition;
  }
}
