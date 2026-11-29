using UnityEngine;

[System.Serializable]
public class ItemStack
{
    public const int MaxStack = 50;
    public ItemType type;
    public int count;
    public bool IsEmpty => count <= 0;
}