using System.Collections.Generic;
using UnityEngine;

public class Assembler : FueledBuilding
{
    private Recipe recipe;
    private ItemStack[] inputs = new ItemStack[0];
    private ItemStack output = new ItemStack();
    private int progress;

    public Recipe CurrentRecipe => recipe;

    public override string DisplayName
    {
        get
        {
            if (recipe == null) return "조립기";
            return "조립기 - " + ItemDatabase.Instance.GetName(recipe.output);
        }
    }
    public override bool HasWork => true;
    public override bool HasRecipe => true;
    public override ItemStack[] InputSlots => inputs;
    public override ItemStack OutputSlot => output;

    private int TicksNeeded
    {
        get
        {
            if (recipe == null) return 1;
            return Mathf.Max(1, Mathf.RoundToInt(recipe.craftTime / 0.25f));
        }
    }
    public override float Progress01
    {
        get
        {
            if (recipe == null) return 0f;
            return progress / (float)TicksNeeded;
        }
    }

    public void SetRecipe(Recipe r, Inventory inv)
    {
        if (r == recipe) return;

        foreach (var stack in GetContents())
        {
            if (stack.type != ItemType.Coal) inv.Add(stack.type, stack.count);
        }

        recipe = r;
        inputs = new ItemStack[r.inputs.Length];
        for (int i = 0; i < inputs.Length; i++)
        {
            inputs[i] = new ItemStack(r.inputs[i], 0);
        }
        output = new ItemStack();
        progress = 0;
    }

    private int InputIndex(ItemType item)
    {
        if (recipe == null) return -1;
        for (int i = 0; i < recipe.inputs.Length; i++)
        {
            if (recipe.inputs[i] == item) return i;
        }
        return -1;
    }

    public override bool CanAccept(ItemType item)
    {
        if (item == ItemType.Coal) return base.CanAccept(item);
        int i = InputIndex(item);
        if (i < 0) return false;
        return inputs[i].count < recipe.inputCounts[i] * 2;
    }

    public override bool CanAcceptManual(ItemType item)
    {
        if (item == ItemType.Coal) return base.CanAccept(item);
        int i = InputIndex(item);
        if (i < 0) return false;
        return inputs[i].count < ItemStack.MaxStack;
    }

    public override void Insert(ItemType item)
    {
        if (item == ItemType.Coal)
        {
            base.Insert(item);
            return;
        }
        int i = InputIndex(item);
        if (i >= 0) inputs[i].count++;
    }

    public override void OnTick()
    {
        if (recipe == null) return;

        for (int i = 0; i < inputs.Length; i++)
        {
            if (inputs[i].count < recipe.inputCounts[i]) return;
        }
        if (output.count + recipe.outputCount > ItemStack.MaxStack) return;
        if (!ConsumeFuel()) return;

        progress++;
        if (progress >= TicksNeeded)
        {
            for (int i = 0; i < inputs.Length; i++)
            {
                inputs[i].count -= recipe.inputCounts[i];
            }
            output.type = recipe.output;
            output.count += recipe.outputCount;
            progress = 0;
        }
    }

    public override ItemType GetTakeable(ItemType filter)
    {
        if (output.count <= 0) return ItemType.None;
        if (filter != ItemType.None && filter != output.type) return ItemType.None;
        return output.type;
    }

    public override void Take(ItemType item)
    {
        output.count--;
    }

    public override List<ItemStack> GetContents()
    {
        List<ItemStack> list = base.GetContents();
        foreach (var stack in inputs)
        {
            if (!stack.IsEmpty) list.Add(new ItemStack(stack.type, stack.count));
        }
        if (!output.IsEmpty) list.Add(new ItemStack(output.type, output.count));
        return list;
    }
}
