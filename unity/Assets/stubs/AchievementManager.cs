  class AchievementManager : Zorro.Core.Singleton<AchievementManager> {
    public System.Collections.Generic.List<AchievementData> allAchievements;
    public System.Collections.Generic.Dictionary<RUNBASEDVALUETYPE, System.Object> runBasedValues;
    public System.Boolean useDebugAscent;
    public System.Int32 debugAscent;
    public System.Int32 MAX_GUIDEBOOK_PAGES;
    public System.Int32 TOTAL_GUIDEBOOK_PAGES;
    public System.String STEAMSTAT_GUIDEBOOK_PREFIX;
  }
