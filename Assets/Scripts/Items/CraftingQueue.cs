using System;
using System.Collections.Generic;
using UnityEngine;

public class CraftingQueue : MonoBehaviour
{
    public const int MaxQueue = 100;

    public List<Recipe> queue = new List<Recipe>();
    public float progress;

    public event Action OnChanged;

    private Inventory inventory;
    private float timer;

    private void Awake()
    {
        inventory = GetComponent<Inventory>();
    }

    public bool CanCraft(Recipe recipe)
    {
        for (int i = 0; i < recipe.inputs.Length; i++)
        {
            if (inventory.Count(recipe.inputs[i]) < recipe.inputCounts[i])
                return false;
        }
        return true;
    }

    public void Enqueue(Recipe recipe)
    {
        if (queue.Count >= MaxQueue || !CanCraft(recipe)) return;
        for (int i = 0; i < recipe.inputs.Length; i++)
        {
            inventory.Remove(recipe.inputs[i], recipe.inputCounts[i]);
        }
        queue.Add(recipe);
        OnChanged?.Invoke();
    }

    public void Cancel(int index)
    {
        if (index < 0 || index >= queue.Count) return;
        Recipe target = queue[index];
        for (int i = 0; i < target.inputs.Length; i++)
        {
            inventory.Add(target.inputs[i], target.inputCounts[i]);
        }
        queue.RemoveAt(index);
        if (index == 0) timer = 0f;
        OnChanged?.Invoke();
    }

    private void Update()
    {
        if (queue.Count == 0)
        {
            progress = 0f;
            return;
        }
        Recipe current = queue[0];
        timer += Time.deltaTime;
        progress = timer / current.craftTime;
        if (timer >= current.craftTime)
        {
            inventory.Add(current.output, current.outputCount);
            SoundManager.Instance.Play(SoundManager.Instance.craft, 0.5f);
            MissionManager.Instance.Report(ObjectiveType.Craft, current.output, current.outputCount);
            queue.RemoveAt(0);
            timer = 0f;
            progress = 0f;
            OnChanged?.Invoke();
        }
    }
}
