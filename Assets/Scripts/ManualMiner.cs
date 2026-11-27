using UnityEngine;
using UnityEngine.EventSystems;

public class ManualMiner : MonoBehaviour
{
    [SerializeField] private float mineTime = 1f;
    [SerializeField] private float reach = 2.5f;

    private float timer;
    private Vector2Int targetCell;
    private Inventory inventory;

    void Awake()
    {
        inventory = GetComponent<Inventory>();
    }

    private ItemType ToItem(OreType ore)
    {
        if (ore == OreType.Iron) return ItemType.IronOre;
        if (ore == OreType.Coal) return ItemType.Coal;
        if (ore == OreType.Copper) return ItemType.CopperOre;
        if (ore == OreType.Stone) return ItemType.Stone;
        
        return ItemType.None;
    }
    
    private void Update()
    {
        Vector3 world = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2Int cell = MapManager.WorldToCell(world);

        OreType hover = MapManager.Instance.GetOre(cell);
        if (EventSystem.current.IsPointerOverGameObject()) { }
        else if (hover != OreType.None) Tooltip.Instance.Show(ItemDatabase.Instance.GetName(ToItem(hover)));
        else Tooltip.Instance.Hide();

        if (!Input.GetMouseButton(1))
        {
            timer = 0;
            return;
        }
        
        if (EventSystem.current.IsPointerOverGameObject()) return;

        if (cell != targetCell)
        {
            timer = 0;
            targetCell = cell;
        }
        
        OreType ore = MapManager.Instance.GetOre(cell);
        if (ore == OreType.None || Vector2.Distance(transform.position, MapManager.CellCenter(cell)) > reach)
        {
            return;
        }
        
        timer += Time.deltaTime;
        
        if (timer > mineTime)
        {
            timer = 0;
            int left = inventory.Add(ToItem(ore), 1);
            if (left > 0) Debug.Log("인벤토리 꽉 참");
        }
    }
}