using UnityEngine;
public class Recipe
{
    public ItemType[] inputs;
    public int[] inputCounts;
    public ItemType output;
    public int outputCount;
    public float craftTime;
    public bool handCraft;

    public Recipe(ItemType[] inputs, int[] inputCounts, ItemType output, int outputCount, float craftTime,
        bool handCraft)
    {
        this.inputs = inputs;
        this.inputCounts = inputCounts;
        this.output = output;
        this.outputCount = outputCount;
        this.craftTime = craftTime;
        this.handCraft = handCraft;
    }
}