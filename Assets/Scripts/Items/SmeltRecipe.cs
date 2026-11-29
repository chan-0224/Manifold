public class SmeltRecipe
{
    public ItemType input;
    public int inputCount;
    public ItemType output;
    public int ticks;

    public SmeltRecipe(ItemType input, int inputCount, ItemType output, int ticks)
    {
        this.input = input;
        this.inputCount = inputCount;
        this.output = output;
        this.ticks = ticks;
    }
}
