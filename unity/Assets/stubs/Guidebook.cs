  class Guidebook : Item {
    public System.Boolean isSinglePage;
    public UnityEngine.Animator anim;
    public System.Int32 currentPageSet;
    public System.Collections.Generic.List<GuidebookSpread> pageSpreads;
    public System.Collections.Generic.List<UnityEngine.RectTransform> pagePrefabs;
    public UnityEngine.Camera renderCamera;
    public UnityEngine.Texture currentRenderTexture;
    public UnityEngine.Texture lastRenderTexture;
    public UnityEngine.Renderer[] pageRenderers;
    public UnityEngine.Transform bookTransform;
    public System.Single readingDistance;
    public UnityEngine.Collider coll;
    public System.Boolean isOpen;
    public UnityEngine.RenderTexture guidebookRenderTexture;
    public System.Int32 BASETEX;
  }
