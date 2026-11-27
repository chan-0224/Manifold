using UnityEngine;
using UnityEngine.Tilemaps;

public class MapManager : MonoBehaviour
{
    public static MapManager Instance;

    public const int Width = 40;
    public const int Height = 30;
    
    [SerializeField] private Tilemap oreTilemap;
    [SerializeField] private Tilemap obstacleTilemap;
    [SerializeField] private TileBase ironTile;
    [SerializeField] private TileBase copperTile;
    [SerializeField] private TileBase coalTile;
    [SerializeField] private TileBase stoneTile;

    private OreType[,] ores;
    private Building[,] buildings;

    private void Awake()
    {
        Instance = this;
        ores = new OreType[Width, Height];
        buildings = new Building[Width, Height];
        int count = 0;

        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                TileBase t = oreTilemap.GetTile(new Vector3Int(x, y, 0));
                ores[x, y] = TileToOre(t);
                
                if (ores[x, y] != OreType.None) count++;
            }
        }
        
        Debug.Log("광석 칸: " + count);
    }

    private OreType TileToOre(TileBase t)
    {
        if (t == ironTile) return OreType.Iron;
        if (t == copperTile) return OreType.Copper;
        if (t == coalTile) return OreType.Coal;
        if (t == stoneTile) return OreType.Stone;
        return OreType.None;
    }

    public bool IsInside(Vector2Int cell)
    {
        if (cell.x >= 0 && cell.x < Width && cell.y >= 0 && cell.y < Height) return true;
        return false;
    }

    public OreType GetOre(Vector2Int cell)
    {
        if (IsInside(cell)) return ores[cell.x, cell.y];
        return OreType.None;
    }

    public Building GetBuilding(Vector2Int cell)
    {
        if (IsInside(cell)) return buildings[cell.x, cell.y];
        return null;
    }

    public bool CanPlace(Vector2Int origin, Vector2Int size)
    {
        for (int x = origin.x; x < origin.x + size.x; x++)
        {
            for (int y = origin.y; y < origin.y + size.y; y++)
            {
                Vector2Int cell = new Vector2Int(x, y);
                if (!IsInside(cell)) return false;

                if (obstacleTilemap != null && obstacleTilemap.GetTile(new Vector3Int(x, y, 0)) != null) 
                    return false;

                if (buildings[x, y] != null) return false;
            }
        }
        return true;
    }

    public void SetArea(Vector2Int origin, Vector2Int size, Building b)
    {
        for (int x = origin.x; x < origin.x + size.x; x++)
        {
            for (int y = origin.y; y < origin.y + size.y; y++)
            {
                buildings[x, y] = b;
            }
        }
    }

    public static Vector2Int WorldToCell(Vector3 world)
    {
        return new Vector2Int(Mathf.FloorToInt(world.x), Mathf.FloorToInt(world.y));
    }

    public static Vector3 CellCenter(Vector2Int cell)
    {
        return new Vector3(cell.x + 0.5f, cell.y + 0.5f, 0f);
    }

    public static Vector3 AreaCenter(Vector2Int origin, Vector2Int size)
    {
        return new Vector3(origin.x + size.x / 2f, origin.y + size.y / 2f, 0f);
    }
}