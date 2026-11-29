using System.Collections.Generic;
using UnityEngine;

public class BurnerDrill : FueledBuilding
{
    [SerializeField] private int ticksPerOre = 8;

    private int progress;
    private ItemType holding = ItemType.None;

    public override string DisplayName => "버너 채굴기";
    public override bool HasWork => true;
    public override float Progress01 => progress / (float)ticksPerOre;

    public override void OnTick()
    {
        if (holding != ItemType.None)
        {
            TryEject();
            return;
        }

        ItemType ore = OreBelow();
        if (ore == ItemType.None) return;
        if (!ConsumeFuel()) return;

        progress++;
        if (progress >= ticksPerOre)
        {
            progress = 0;
            holding = ore;
            TryEject();
        }
    }

    private ItemType OreBelow()
    {
        return MapManager.OreToItem(MapManager.Instance.FirstOre(Origin, Size));
    }

    private Vector2Int OutputCell()
    {
        switch (Dir)
        {
            case Direction.Up: return new Vector2Int(Origin.x + 1, Origin.y + 2);
            case Direction.Right: return new Vector2Int(Origin.x + 2, Origin.y);
            case Direction.Down: return new Vector2Int(Origin.x, Origin.y - 1);
            default: return new Vector2Int(Origin.x - 1, Origin.y + 1);
        }
    }

    private void TryEject()
    {
        Vector2Int cell = OutputCell();
        Building b = MapManager.Instance.GetBuilding(cell);

        if (b == null)
        {
            if (!MapManager.Instance.CanPlace(cell, Vector2Int.one)) return;
            Building pile = BuildingCatalog.Instance.Spawn(BuildingCatalog.Instance.PilePrefab, cell, Vector2Int.one, Direction.Up);
            pile.Insert(holding);
            holding = ItemType.None;
        }
        else if ((b is ItemPile || b is Belt) && b.CanAccept(holding))
        {
            b.Insert(holding);
            holding = ItemType.None;
        }
    }

    public override List<ItemStack> GetContents()
    {
        List<ItemStack> list = base.GetContents();
        if (holding != ItemType.None) list.Add(new ItemStack { type = holding, count = 1 });
        return list;
    }
}
