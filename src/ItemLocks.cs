using System.Collections.Generic;

namespace SlotLock
{
    internal static class ItemLocks
    {
        private const string LockKey = "cynera.SlotLock.Locked";

        internal static bool IsMarked(ItemDrop.ItemData item) =>
            item?.m_customData?.ContainsKey(LockKey) == true;

        internal static bool IsProtected(ItemDrop.ItemData item, bool protectHotbarRow) =>
            item != null && (IsMarked(item) || (protectHotbarRow && item.m_gridPos.y == 0));

        internal static void Mark(ItemDrop.ItemData item)
        {
            item.m_customData ??= new Dictionary<string, string>();
            item.m_customData[LockKey] = "true";
        }

        internal static void Toggle(ItemDrop.ItemData item)
        {
            if (item.m_customData?.Remove(LockKey) == true) return;
            Mark(item);
        }

        internal static void PreserveOnMerge(ItemDrop.ItemData source, ItemDrop.ItemData destination)
        {
            if (IsMarked(source) && !IsMarked(destination)) Mark(destination);
        }
    }
}
