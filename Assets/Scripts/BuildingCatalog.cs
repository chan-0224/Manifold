using UnityEngine;

[System.Serializable]
public class BuildingEntry
{
    public ItemType item;
    public Building prefab;
    public Vector2Int size = Vector2Int.one;
    public bool rotatable;
}

public class BuildingCatalog : MonoBehaviour
{
    public static BuildingCatalog Instance;

    [SerializeField] private BuildingEntry[] entries;
    [SerializeField] private ItemPile pilePrefab;

    public ItemPile PilePrefab => pilePrefab;

    private void Awake()
    {
        Instance = this;
    }

    public BuildingEntry Find(ItemType item)
    {
        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].item == item) return entries[i];
        }
        return null;
    }

    public Building Spawn(Building prefab, Vector2Int origin, Vector2Int size, Direction dir)
    {
        Building building =  Instantiate(prefab);
        building.Init(origin, size, dir);
        MapManager.Instance.SetArea(origin, size, building);
        TickManager.Instance.Register(building);
        return building;
    }
}
