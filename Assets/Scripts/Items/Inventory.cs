using System;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public const int SlotCount = 30;
    public ItemStack[] slots = new ItemStack[SlotCount];
    
    public event Action OnChanged;

    private void Awake()
    {
        for (int i = 0; i < SlotCount; i++)
        {
            slots[i] = new ItemStack();
        }
    }

    public void NotifyChanged()
    {
        OnChanged?.Invoke();
    }

    public int Add(ItemType type, int amount)
    {
        foreach (var slot in slots)
        {
            if (slot.type == type && slot.count < ItemStack.MaxStack)
            {
                int put = Mathf.Min(amount, ItemStack.MaxStack - slot.count);
                slot.count += put;
                amount -= put;
            }
            
            if (amount <= 0) break;
        }

        foreach (var slot in slots)
        {
            if (amount <= 0) break;
            if (slot.IsEmpty)
            {
                slot.type = type;
                int put = Mathf.Min(amount, ItemStack.MaxStack - slot.count);
                slot.count += put;
                amount -= put;
            }
        }

        OnChanged?.Invoke();
        return amount;
    }

    public int Count(ItemType type)
    {
        int total = 0;
        foreach (var slot in slots)
        {
            if (slot.type == type) total += slot.count;
        }
        return total;
    }
    
    public bool Remove(ItemType type, int amount)
    {
        if (Count(type) < amount) return false;

        for (int i = SlotCount - 1; i >= 0; i--)
        {
            if (slots[i].type != type) continue;
            int pop = Mathf.Min(amount, slots[i].count);
            slots[i].count -= pop;
            amount -= pop;
            if  (slots[i].count == 0) slots[i].type = ItemType.None;
        }

        OnChanged?.Invoke();
        return true;
    }
}
