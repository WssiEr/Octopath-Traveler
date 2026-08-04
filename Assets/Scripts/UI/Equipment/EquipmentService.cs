using JetBrains.Annotations;
using UnityEngine;

public static class EquipmentService
{
    public static List<EquipmentItemSO> BuildCandidates(InventoryManager inventory, EquipSlot targetSlot)
    {
        List<EquipmentItemSO> result = new() { null };

        for (int i = 0; i < inventory.CurrentInventory.Count; i++)
        {
            var item = inventory.CurrentInventory[i];
            if (item == null || item.Quantity <= 0)
                continue;

            if (item.ItemDefinition is not EquipmentItemSO equipmentItem)
                continue;

            if (!IsSlotcompatible(equipmentItem, targetSlot))
                continue;

            result.Add(equipmentItem);
        }

        return result;
    }

    private static bool IsSlotcompatible(EquipmentItemSO item, EquipSlot targetSlot)
    {
        if (item == null)
            return false;
        switch (item.category)
        {
            case EquipmentCategory.Weapon:
                return targetSlot == (EquipSlot)(int)item.weaponType - 1;
            case EquipmentCategory.Shield:
                return targetSlot == EquipSlot.Shield;
            case EquipmentCategory.Head:
                return targetSlot == EquipSlot.Head;
            case EquipmentCategory.Body:
                return targetSlot == EquipSlot.Body;
            case EquipmentCategory.Accessory:
                return targetSlot == EquipSlot.Accessory1 || targetSlot == EquipSlot.Accessory2;
            default: return false;
        }
    }

    public static int GetAvailableItemCount(InventoryManager inventory, PartyManager partyManager,
        ItemDefinitionSO item)
    {
        if (item == null)
            return 0;
        int totalQuantity = inventory.GetItemQuantity(item);

        if (totalQuantity <= 0)
            return 0;
        int equipmentCount = 0;
        for (int i = 0; i < partyManager.PartyMembers.Count; i++)
        {
            equipmentCount += partyManager.PartyMembers[i].GetEquippedItemCount(item);
        }

        return totalQuantity - equipmentCount;
    }

    public static StatBlock BulidPreviewTotalStats(CharacterRuntimeData member, EquipSlot slot,
        EquipmentItemSO previewItem)
    {
        if (member == null) return StatBlock.Zero;
        StatBlock previewTotal = member.GetTotalStats();
        EquipmentItemSO currentItem = member.GetEquippedItem(slot);

        if (currentItem != null)
        {
            previewTotal += currentItem.statBonus * -1f;
        }

        if (previewItem != null)
        {
            previewTotal += previewItem.statBonus;
        }

        return previewTotal;
    }
}