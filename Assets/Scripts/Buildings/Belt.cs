using System.Collections.Generic;
using UnityEngine;

public class Belt : Building
{
    [SerializeField] private SpriteRenderer itemIcon;

    private ItemType item = ItemType.None;
    private bool moved;

    public override string DisplayName => "운송 벨트";
    public override int Phase => 2;

    public override bool CanAccept(ItemType i)
    {
        return item == ItemType.None;
    }

    public override void Insert(ItemType i)
    {
        item = i;
        Refresh();
    }

    public override ItemType GetTakeable(ItemType filter)
    {
        if (item == ItemType.None) return ItemType.None;
        if (filter != ItemType.None && filter != item) return ItemType.None;
        return item;
    }

    public override void Take(ItemType i)
    {
        item = ItemType.None;
        Refresh();
    }

    public void ResetMoved()
    {
        moved = false;
    }

    public void Step()
    {
        if (moved) return;
        moved = true;

        if (item == ItemType.None) return;

        Belt next = MapManager.Instance.GetBuilding(Origin + DirectionUtil.ToVector(Dir)) as Belt;
        if (next == null) return;

        next.Step();

        if (next.item == ItemType.None)
        {
            next.item = item;
            next.Refresh();
            item = ItemType.None;
            Refresh();
        }
    }

    public override void OnTick()
    {
    }

    private void Refresh()
    {
        itemIcon.enabled = item != ItemType.None;
        if (itemIcon.enabled) itemIcon.sprite = ItemDatabase.Instance.GetIcon(item);
    }

    public override List<ItemStack> GetContents()
    {
        List<ItemStack> list = new List<ItemStack>();
        if (item != ItemType.None) list.Add(new ItemStack(item, 1));
        return list;
    }
}
