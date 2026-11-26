using UnityEngine;
using System.Collections.Generic;

public static class RecipeBook
{
    public static readonly List<Recipe> All = new List<Recipe>
    {
        new Recipe(new[] { ItemType.CopperPlate }, new[] { 1 }, 
            ItemType.CopperCable, 2, 0.5f, true),
        new Recipe(new[] { ItemType.IronPlate },   new[] { 2 }, 
            ItemType.Gear,        1, 1f,   true),
        new Recipe(new[] { ItemType.Stone }, new[] { 5 },
            ItemType.StoneFurnace, 1, 1f, true),
        new Recipe(new[] { ItemType.Gear, ItemType.IronPlate },   new[] { 1, 1 },
            ItemType.Belt, 2, 1f, true),
        new Recipe(new[] { ItemType.IronPlate, ItemType.CopperCable }, new[] { 1, 3 },
            ItemType.Circuit, 1, 1.5f, true),
        new Recipe(new[] { ItemType.Gear, ItemType.IronPlate }, new[] { 1, 1 },
            ItemType.BurnerInserter, 1, 1.5f, true),
        new Recipe(new[] { ItemType.IronPlate }, new[] { 8 },
            ItemType.IronChest, 1, 1.5f, true),
        new Recipe(new[] { ItemType.Gear, ItemType.IronPlate, ItemType.StoneFurnace }, new[] { 3, 3, 1 },
            ItemType.BurnerDrill, 1, 4f, true),
        new Recipe(new[] { ItemType.Circuit, ItemType.Gear, ItemType.IronPlate }, new[] { 3, 5, 9 },
            ItemType.Assembler, 1, 5f, true),
    };

    public static Recipe Find(ItemType output) {
        foreach (var recipe in All) if (recipe.output == output) return recipe;
        return null;
    }
}
