using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace SlotLock.Patches
{
    /// <summary>Modifier + left-click on one of your own slots toggles its lock.</summary>
    [HarmonyPatch(typeof(InventoryGrid), "OnLeftDown")]
    internal static class InventoryGrid_OnLeftDown_Patch
    {
        private static bool Prefix(InventoryGrid __instance, UIInputHandler clickHandler)
        {
            if (clickHandler == null) return true;
            if (!ZInput.GetKey(ModConfig.ToggleModifier.Value, logWarning: false)) return true;

            Player player = Player.m_localPlayer;
            if (player == null) return true;
            if (!ReferenceEquals(__instance.GetInventory(), player.GetInventory())) return true;

            InventoryElement element = clickHandler.GetComponent<InventoryElement>();
            if (element == null) return true;

            LockedSlots.Toggle(element.Position);
            return false; // swallow the click so we don't also pick the item up
        }
    }

    /// <summary>Refreshes the lock indicators after the player grid has laid itself out.</summary>
    [HarmonyPatch(typeof(InventoryGrid), "UpdateGui")]
    internal static class InventoryGrid_UpdateGui_Patch
    {
        private static void Postfix(InventoryGrid __instance, List<InventoryElement> ___m_elements)
        {
            Player player = Player.m_localPlayer;
            if (player == null) return;
            if (!ReferenceEquals(__instance.GetInventory(), player.GetInventory())) return;

            bool show = ModConfig.ShowOverlay.Value;
            LockOverlayStyle style = ModConfig.OverlayStyle.Value;

            foreach (InventoryElement element in ___m_elements)
            {
                if (element == null) continue;

                bool visible = show && LockedSlots.IsLocked(element.Position);
                SlotIndicator indicator = element.GetComponent<SlotIndicator>();
                if (indicator == null)
                {
                    if (!visible) continue;
                    indicator = element.gameObject.AddComponent<SlotIndicator>();
                }

                indicator.Refresh(element, visible, style);
            }
        }
    }
}
