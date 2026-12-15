using HarmonyLib;

namespace SlotLock.Patches
{
    [HarmonyPatch(typeof(InventoryGui), "DoCrafting")]
    internal static class ItemUpgradePatch
    {
        private static void Prefix(Player player, ItemDrop.ItemData ___m_craftUpgradeItem, out ItemDrop.ItemData __state)
        {
            __state = null;
            if (player == null || player != Player.m_localPlayer || !ItemLocks.IsMarked(___m_craftUpgradeItem)) return;
            if (player.GetInventory().ContainsItem(___m_craftUpgradeItem)) __state = ___m_craftUpgradeItem;
        }

        private static void Postfix(Player player, ItemDrop.ItemData __state)
        {
            if (__state == null) return;

            Inventory inventory = player.GetInventory();
            ItemDrop.ItemData upgraded = inventory.GetItemAt(__state.m_gridPos.x, __state.m_gridPos.y);
            if (upgraded == null || upgraded.m_shared.m_name != __state.m_shared.m_name ||
                upgraded.m_quality == __state.m_quality || inventory.ContainsItem(__state)) return;

            // The game replaces the ItemData when upgrading gear in place.
            ItemLocks.Mark(upgraded);
        }
    }
}
