[System.Serializable]
public class Objective
{
    public string text;
    public ObjectiveType type;
    public ItemType item;
    public int required = 1;

    [System.NonSerialized] public int current;
    [System.NonSerialized] public bool done;
}
