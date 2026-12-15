using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;

namespace SlotLock.Patches
{
    [HarmonyPatch]
    internal static class InventoryStackMergePatch
    {
        private static readonly FieldInfo StackField =
            AccessTools.Field(typeof(ItemDrop.ItemData), nameof(ItemDrop.ItemData.m_stack));

        private static IEnumerable<MethodBase> TargetMethods()
        {
            yield return AccessTools.Method(typeof(Inventory), nameof(Inventory.AddItem), new[] { typeof(ItemDrop.ItemData) });
            yield return AccessTools.Method(typeof(Inventory), nameof(Inventory.AddItem), new[] { typeof(ItemDrop.ItemData), typeof(Vector2i) });
            yield return AccessTools.Method(typeof(Inventory), nameof(Inventory.AddItem),
                new[] { typeof(ItemDrop.ItemData), typeof(int), typeof(int), typeof(int), typeof(bool) });
        }

        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            MethodInfo setStack = AccessTools.Method(typeof(InventoryStackMergePatch), nameof(SetStack));
            foreach (CodeInstruction instruction in instructions)
            {
                if (instruction.StoresField(StackField))
                {
                    // At stfld the destination and updated count are already on the evaluation stack.
                    // Pass the incoming item too, so the lock is set before Inventory.Changed saves it.
                    instruction.opcode = OpCodes.Ldarg_1;
                    instruction.operand = null;
                    yield return instruction;
                    yield return new CodeInstruction(OpCodes.Call, setStack);
                }
                else
                {
                    yield return instruction;
                }
            }
        }

        private static void SetStack(ItemDrop.ItemData destination, int count, ItemDrop.ItemData source)
        {
            if (count > destination.m_stack && !ReferenceEquals(destination, source))
                ItemLocks.PreserveOnMerge(source, destination);

            destination.m_stack = count;
        }
    }

    [HarmonyPatch(typeof(ItemDrop), "AutoStackItems")]
    internal static class DroppedStackMergePatch
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            FieldInfo itemData = AccessTools.Field(typeof(ItemDrop), nameof(ItemDrop.m_itemData));
            FieldInfo stack = AccessTools.Field(typeof(ItemDrop.ItemData), nameof(ItemDrop.ItemData.m_stack));
            MethodInfo merge = AccessTools.Method(typeof(DroppedStackMergePatch), nameof(GetMergedStackAmount));
            List<CodeInstruction> code = instructions.ToList();

            // Match the source count used in the actual addition, after the game's capacity check.
            for (int i = 1; i < code.Count - 2; i++)
            {
                if (!code[i - 1].LoadsField(itemData) || !code[i].LoadsField(stack) ||
                    code[i + 1].opcode != OpCodes.Add || !code[i + 2].StoresField(stack)) continue;

                code[i].opcode = OpCodes.Ldarg_0;
                code[i].operand = null;
                code.Insert(i + 1, new CodeInstruction(OpCodes.Call, merge));
                return code;
            }

            SlotLockPlugin.Log.LogWarning("Could not preserve item locks when dropped stacks merge on this Valheim version.");
            return code;
        }

        private static int GetMergedStackAmount(ItemDrop.ItemData source, ItemDrop destination)
        {
            ItemLocks.PreserveOnMerge(source, destination.m_itemData);
            return source.m_stack;
        }
    }
}
