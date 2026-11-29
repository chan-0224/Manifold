[System.Serializable]
public class Mission
{
    public string title;
    public bool sequential;
    public Objective[] objectives;
    public DialogueLine[] intro;
    public DialogueLine[] outro;
}
