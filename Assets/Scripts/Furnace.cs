using System.Collections.Generic;
using UnityEngine;

public class Furnace : FueledBuilding
{
    [SerializeField] private SpriteRenderer artRenderer;
    [SerializeField] private Sprite offSprite;
    [SerializeField] private Sprite onSprite;

    private ItemStack input = new ItemStack();
    private ItemStack output = new ItemStack();
    private int progress;
    private int workTicks;

    public override string DisplayName => "석재 용광로";
    public override bool HasWork => true;
    public override ItemStack[] InputSlots => new[] { input };
    public override ItemStack OutputSlot => output;

    public override float Progress01
    {
        get
        {
            SmeltRecipe r = input.IsEmpty ? null : RecipeBook.FindSmelt(input.type);
            if (r == null) return 0f;
            return progress / (float)r.ticks;
        }
    }

    public override bool CanAccept(ItemType item)
    {
        if (item == ItemType.Coal) return base.CanAccept(item);

        SmeltRecipe r = RecipeBook.FindSmelt(item);
        if (r == null) return false;
        if (!input.IsEmpty && input.type != item) return false;
        if (input.count >= ItemStack.MaxStack) return false;
        if (!output.IsEmpty && output.type != r.output) return false;
        return true;
    }

    public override void Insert(ItemType item)
    {
        if (item == ItemType.Coal)
        {
            base.Insert(item);
            return;
        }
        input.type = item;
        input.count++;
    }

    public override void OnTick()
    {
        if (workTicks > 0) workTicks--;
        SetLit(workTicks > 0);

        if (input.IsEmpty)
        {
            progress = 0;
            return;
        }

        SmeltRecipe r = RecipeBook.FindSmelt(input.type);
        if (r == null || input.count < r.inputCount) return;
        if (!output.IsEmpty && (output.type != r.output || output.count >= ItemStack.MaxStack)) return;
        if (!ConsumeFuel()) return;

        progress++;
        workTicks = 2;
        if (progress >= r.ticks)
        {
            input.count -= r.inputCount;
            output.type = r.output;
            output.count++;
            progress = 0;
        }
    }

    private void SetLit(bool lit)
    {
        if (artRenderer == null) return;
        artRenderer.sprite = lit ? onSprite : offSprite;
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
        if (!input.IsEmpty) list.Add(new ItemStack { type = input.type, count = input.count });
        if (!output.IsEmpty) list.Add(new ItemStack { type = output.type, count = output.count });
        return list;
    }
}
