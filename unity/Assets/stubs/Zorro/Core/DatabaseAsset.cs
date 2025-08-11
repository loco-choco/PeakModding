namespace Zorro.Core {
  class DatabaseAsset<ItemDatabase, Item> : Zorro.Core.SingletonAsset<ItemDatabase> {
    public System.Collections.Generic.List<Item> Objects;
  }
}
