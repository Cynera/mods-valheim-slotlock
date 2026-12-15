using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using BepInEx;
using HarmonyLib;

namespace SlotLock.Patches
{
    [HarmonyPatch(typeof(PlayerProfile), nameof(PlayerProfile.LoadPlayerData))]
    internal static class LegacySlotLocksPatch
    {
        private const string MigrationKey = "cynera.SlotLock.MigratedSlotLocks";

        private static void Postfix(PlayerProfile __instance, Player player)
        {
            if (player == null || player != Player.m_localPlayer) return;
            if (player.m_customData?.ContainsKey(MigrationKey) == true) return;

            string name = __instance.GetName();
            if (string.IsNullOrEmpty(name)) name = "character";
            foreach (char invalid in Path.GetInvalidFileNameChars()) name = name.Replace(invalid, '_');

            string id = __instance.GetPlayerID().ToString(CultureInfo.InvariantCulture);
            string path = Path.Combine(Paths.ConfigPath, "SlotLock", name + "_" + id + ".txt");
            if (!File.Exists(path)) return;

            player.m_customData ??= new Dictionary<string, string>();
            Migrate(player.GetInventory(), player.m_customData, path);
        }

        private static void Migrate(Inventory inventory, Dictionary<string, string> characterData, string path)
        {
            if (characterData.ContainsKey(MigrationKey)) return;

            string[] positions;
            try
            {
                positions = File.ReadAllLines(path);
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                SlotLockPlugin.Log.LogWarning("Could not migrate saved slot locks: " + e.Message);
                return;
            }

            int migrated = 0;
            foreach (string position in positions)
            {
                string[] coordinates = position.Split(',');
                if (coordinates.Length != 2 ||
                    !int.TryParse(coordinates[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int x) ||
                    !int.TryParse(coordinates[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int y)) continue;

                ItemDrop.ItemData item = inventory.GetItemAt(x, y);
                if (item == null || ItemLocks.IsMarked(item)) continue;

                ItemLocks.Mark(item);
                migrated++;
            }

            // The migration marker and the item data are saved together in the character save.
            characterData[MigrationKey] = "true";
            SlotLockPlugin.Log.LogInfo("Migrated " + migrated + " item lock(s) from the legacy slot file.");
        }
    }
}
