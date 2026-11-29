using UnityEngine;

public enum Speaker { Claire, Lucas }
public enum Expression { Normal, Smile, Panic, Warning }

[System.Serializable]
public class DialogueLine
{
    public Speaker speaker;
    public Expression expression;
    [TextArea(2, 4)] public string text;
}
