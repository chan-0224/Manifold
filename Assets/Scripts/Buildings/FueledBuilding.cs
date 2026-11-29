using System.Collections.Generic;
using UnityEngine;

public abstract class FueledBuilding : Building
{
    [SerializeField] protected int ticksPerCoal = 48;

    protected ItemStack fuel = new ItemStack { type = ItemType.Coal };
    protected int burnLeft;

    protected bool ConsumeFuel()
    {
        if (burnLeft > 0)
        {
            burnLeft--;
            return true;
        }

        if (fuel.count > 0)
        {
            fuel.count--;
            burnLeft = ticksPerCoal - 1;
            return true;
        }

        return false;
    }

    public override bool CanAccept(ItemType item)
    {
        return item == ItemType.Coal && fuel.count < ItemStack.MaxStack;
    }

    public override void Insert(ItemType item)
    {
        if (item == ItemType.Coal) fuel.count++;
    }

    public void TakeFuel(Inventory inv)
    {
        if (fuel.count <= 0) return;
        int left = inv.Add(ItemType.Coal, fuel.count);
        fuel.count = left;
    }

    public override List<ItemStack> GetContents()
    {
        List<ItemStack> list = new List<ItemStack>();
        if (fuel.count > 0) list.Add(new ItemStack { type = ItemType.Coal, count = fuel.count });
        return list;
    }

    public override bool UsesFuel => true;
    public override ItemStack FuelSlot => fuel;
    public override float Fuel01 => burnLeft / (float)ticksPerCoal;
}
