using System.Collections.Generic;
using UnityEngine;

public class Chest : Building
{
    [SerializeField] private int slotCount = 16;

    protected ItemStack[] slots;

    public override string DisplayName => "철 상자";
    public override bool HasStorage => true;
    public override ItemStack[] StorageSlots => slots;

    protected virtual void Awake()
    {
        slots = new ItemStack[slotCount];
        for (int i = 0; i < slotCount; i++)
        {
            slots[i] = new ItemStack();
        }
    }

    public override bool CanAccept(ItemType item)
    {
        foreach (var slot in slots)
        {
            if (slot.IsEmpty) return true;
            if (slot.type == item && slot.count < ItemStack.MaxStack) return true;
        }
        return false;
    }

    public override void Insert(ItemType item)
    {
        foreach (var slot in slots)
        {
            if (!slot.IsEmpty && slot.type == item && slot.count < ItemStack.MaxStack)
            {
                slot.count++;
                return;
            }
        }

        foreach (var slot in slots)
        {
            if (slot.IsEmpty)
            {
                slot.type = item;
                slot.count = 1;
                return;
            }
        }
    }

    public override ItemType GetTakeable(ItemType filter)
    {
        foreach (var slot in slots)
        {
            if (slot.IsEmpty) continue;
            if (filter == ItemType.None || slot.type == filter) return slot.type;
        }
        return ItemType.None;
    }

    public override void Take(ItemType item)
    {
        for (int i = slots.Length - 1; i >= 0; i--)
        {
            if (!slots[i].IsEmpty && slots[i].type == item)
            {
                slots[i].count--;
                return;
            }
        }
    }

    public void TakeSlot(int index, Inventory inv)
    {
        ItemStack slot = slots[index];
        if (slot.IsEmpty) return;
        slot.count = inv.Add(slot.type, slot.count);
    }

    public override void OnTick()
    {
    }

    public override List<ItemStack> GetContents()
    {
        List<ItemStack> list = new List<ItemStack>();
        foreach (var slot in slots)
        {
            if (!slot.IsEmpty) list.Add(new ItemStack { type = slot.type, count = slot.count });
        }
        return list;
    }
}
