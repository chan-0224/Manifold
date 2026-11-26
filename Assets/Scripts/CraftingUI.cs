using System.Collections.Generic;
using UnityEngine;

public class CraftingUI : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private CraftingQueue craftingQueue;
    [SerializeField] private RecipeButtonUI buttonPrefab;
    [SerializeField] private Transform buttonParent;
    [SerializeField] private RecipeInfoUI info;

    private List<RecipeButtonUI> buttons = new List<RecipeButtonUI>();

    private void Start()
    {
        foreach (var recipe in RecipeBook.All)
        {
            if (!recipe.handCraft) continue;

            var btn = Instantiate(buttonPrefab, buttonParent);
            btn.Setup(recipe, craftingQueue, info);
            buttons.Add(btn);
        }
        inventory.OnChanged += Refresh;
        Refresh();
    }

    private void Refresh()
    {
        foreach (var btn in buttons) btn.Refresh();
    }
}
