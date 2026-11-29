using UnityEngine;
using UnityEngine.EventSystems;

public class ManualMiner : MonoBehaviour
{
    [SerializeField] private float mineTime = 1f;
    [SerializeField] private float reach = 2.5f;
    [SerializeField] private float removeTime = 0.5f;
    [SerializeField] private float removeRange = 10f;
    [SerializeField] private LineRenderer laser;

    private float timer;
    private Vector2Int targetCell;
    private Inventory inventory;
    private BuildController buildController;
    private bool beam;
    private Vector3 beamTarget;

    void Awake()
    {
        inventory = GetComponent<Inventory>();
        buildController = GetComponent<BuildController>();
    }

    private void Update()
    {
        beam = false;
        if (Time.timeScale == 0f || DialogueManager.Busy) return;

        Vector3 world = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2Int cell = MapManager.WorldToCell(world);

        Building hoverBuilding = MapManager.Instance.GetBuilding(cell);
        OreType hover = MapManager.Instance.GetOre(cell);
        if (EventSystem.current.IsPointerOverGameObject()) { }
        else if (hoverBuilding != null) Tooltip.Instance.Show(hoverBuilding.DisplayName);
        else if (hover != OreType.None) Tooltip.Instance.Show(ItemDatabase.Instance.GetName(MapManager.OreToItem(hover)));
        else Tooltip.Instance.Hide();

        if (!Input.GetMouseButton(1) || buildController.HasHand)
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

        Building b = MapManager.Instance.GetBuilding(cell);
        if (b != null)
        {
            RemoveBuilding(b);
            return;
        }

        OreType ore = MapManager.Instance.GetOre(cell);
        if (ore == OreType.None || Vector2.Distance(transform.position, MapManager.CellCenter(cell)) > reach)
        {
            return;
        }

        timer += Time.deltaTime;
        beam = true;
        beamTarget = MapManager.CellCenter(cell);

        if (timer > mineTime)
        {
            timer = 0;
            int left = inventory.Add(MapManager.OreToItem(ore), 1);
            SoundManager.Instance.PlayRandom(SoundManager.Instance.mine, 0.6f);
            if (left > 0) Debug.Log("인벤토리 꽉 참");
        }
    }

    private void RemoveBuilding(Building b)
    {
        if (Vector2.Distance(transform.position, b.transform.position) > removeRange) return;

        if (b is ItemPile)
        {
            ((ItemPile)b).PickUpAll(inventory);
            SoundManager.Instance.Play(SoundManager.Instance.pickUp);
            return;
        }

        if (!b.CanDeconstruct) return;

        timer += Time.deltaTime;
        beam = true;
        beamTarget = b.transform.position;
        if (timer < removeTime) return;
        timer = 0;

        inventory.Add(b.Item, 1);
        foreach (var stack in b.GetContents())
        {
            inventory.Add(stack.type, stack.count);
        }

        SoundManager.Instance.Play(SoundManager.Instance.remove, 0.7f);
        MapManager.Instance.SetArea(b.Origin, b.Size, null);
        Destroy(b.gameObject);
    }

    private void LateUpdate()
    {
        laser.enabled = beam;
        SoundManager.Instance.SetLaser(beam);
        if (!beam) return;

        Vector3 start = transform.position + new Vector3(0.15f, 0.1f, 0f);
        Vector3 end = beamTarget + (Vector3)(Random.insideUnitCircle * 0.12f);
        laser.SetPosition(0, start);
        laser.SetPosition(1, end);
        laser.widthMultiplier = 0.09f + Mathf.Sin(Time.time * 50f) * 0.03f;
    }
}
