using UnityEngine;

public class ItemPile : Building
{
    public const int Max = 5;

    [SerializeField] private SpriteRenderer icon;

    private ItemType type = ItemType.None;
    private int count;

    public override string DisplayName => ItemDatabase.Instance.GetName(type) + " " + count;

    public override bool CanAccept(ItemType item)
    {
        return (count == 0 || item == type) && count < Max;
    }

    public override void Insert(ItemType item)
    {
        type = item;
        count++;
        icon.sprite = ItemDatabase.Instance.GetIcon(type);
    }

    public override ItemType GetTakeable(ItemType filter)
    {
        if (count <= 0) return ItemType.None;
        if (filter != ItemType.None && filter != type) return ItemType.None;
        return type;
    }

    public override void Take(ItemType item)
    {
        count--;
        if (count <= 0) RemoveSelf();
    }

    public override void OnTick()
    {
    }

    public void PickUpAll(Inventory inv)
    {
        int left = inv.Add(type, count);
        if (left == 0) RemoveSelf();
        else count = left;
    }

    public void RemoveSelf()
    {
        if (MapManager.Instance.GetBuilding(Origin) == this) MapManager.Instance.SetArea(Origin, Size, null);
        Destroy(gameObject);
    }
}
