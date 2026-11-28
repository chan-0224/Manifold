using System.Collections.Generic;
using UnityEngine;

public class Inserter : FueledBuilding
{
    [SerializeField] private int moveTicks = 2;
    [SerializeField] private Transform arm;
    [SerializeField] private SpriteRenderer heldIcon;

    private ItemType held = ItemType.None;
    private int timer;

    public bool UseFilter;
    public ItemType FilterItem = ItemType.None;

    public override string DisplayName => "버너 인서터";
    public override int Phase => 1;
    public override bool HasFilter => true;

    private Vector2Int BackCell => Origin - DirectionUtil.ToVector(Dir);
    private Vector2Int FrontCell => Origin + DirectionUtil.ToVector(Dir);

    public override void Init(Vector2Int origin, Vector2Int size, Direction dir)
    {
        base.Init(origin, size, dir);
        burnLeft = 5;
    }

    public override void OnTick()
    {
        if (held != ItemType.None)
        {
            timer++;
            if (timer >= moveTicks && Deliver(held)) held = ItemType.None;
            return;
        }

        Building source = MapManager.Instance.GetBuilding(BackCell);
        if (source == null) return;

        ItemType item = source.GetTakeable(UseFilter ? FilterItem : ItemType.None);
        if (item == ItemType.None) return;
        if (!CanDeliver(item)) return;
        if (!ConsumeFuel()) return;

        source.Take(item);
        held = item;
        timer = 0;
    }

    private bool CanDeliver(ItemType item)
    {
        Building b = MapManager.Instance.GetBuilding(FrontCell);
        if (b == null) return MapManager.Instance.CanPlace(FrontCell, Vector2Int.one);
        return b.CanAccept(item);
    }

    private bool Deliver(ItemType item)
    {
        Building b = MapManager.Instance.GetBuilding(FrontCell);
        if (b == null)
        {
            if (!MapManager.Instance.CanPlace(FrontCell, Vector2Int.one)) return false;
            Building pile = BuildingCatalog.Instance.Spawn(BuildingCatalog.Instance.PilePrefab, FrontCell, Vector2Int.one, Direction.Up);
            pile.Insert(item);
            return true;
        }

        if (!b.CanAccept(item)) return false;
        b.Insert(item);
        return true;
    }

    private void Update()
    {
        float target = held != ItemType.None ? 0f : 180f;
        arm.localRotation = Quaternion.RotateTowards(arm.localRotation, Quaternion.Euler(0f, 0f, target), 720f * Time.deltaTime);

        heldIcon.enabled = held != ItemType.None;
        if (heldIcon.enabled) heldIcon.sprite = ItemDatabase.Instance.GetIcon(held);
    }

    public override List<ItemStack> GetContents()
    {
        List<ItemStack> list = base.GetContents();
        if (held != ItemType.None) list.Add(new ItemStack { type = held, count = 1 });
        return list;
    }
}
