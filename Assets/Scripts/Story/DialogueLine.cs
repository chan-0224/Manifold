using UnityEngine;

public enum Speaker { Claire, Lucas }

[System.Serializable]
public class DialogueLine
{
    public Speaker speaker;
    [TextArea(2, 4)] public string text;
}
