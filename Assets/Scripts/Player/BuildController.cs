using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BuildController : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private SpriteRenderer ghost;
    [SerializeField] private Image handIcon;
    [SerializeField] private SpriteRenderer takeMarker;
    [SerializeField] private SpriteRenderer putMarker;
    [SerializeField] private float buildRange = 10f;
    [SerializeField] private Color okColor = new Color(0.5f, 1f, 0.5f, 0.6f);
    [SerializeField] private Color badColor = new Color(1f, 0.4f, 0.4f, 0.6f);

    private ItemType hand = ItemType.None;
    private Direction dir = Direction.Up;
    private Vector2Int lastOrigin = new Vector2Int(-999, -999);

    public bool HasHand => hand != ItemType.None;

    public void SetHand(ItemType item)
    {
        if (BuildingCatalog.Instance.Find(item) == null) return;
        hand = item;
        dir = Direction.Up;
        lastOrigin = new Vector2Int(-999, -999);
        handIcon.sprite = ItemDatabase.Instance.GetIcon(item);
    }

    private void ClearHand()
    {
        hand = ItemType.None;
    }

    private void Update()
    {
        if (Time.timeScale == 0f || DialogueManager.Busy) return;

        Vector3 world = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2Int cell = MapManager.WorldToCell(world);
        bool overUI = EventSystem.current.IsPointerOverGameObject();

        if (hand == ItemType.None)
        {
            ghost.enabled = false;
            handIcon.enabled = false;
            takeMarker.enabled = false;
            putMarker.enabled = false;
            if (!overUI && Input.GetMouseButtonDown(0)) ClickBuilding(cell);
            return;
        }

        BuildingEntry entry = BuildingCatalog.Instance.Find(hand);

        handIcon.enabled = true;
        handIcon.rectTransform.position = (Vector2)Input.mousePosition + new Vector2(24f, -24f);

        Vector2Int origin = cell - (entry.size - Vector2Int.one) / 2;
        Vector3 center = MapManager.AreaCenter(origin, entry.size);

        ghost.enabled = true;
        ghost.sprite = entry.prefab.GetComponentInChildren<SpriteRenderer>().sprite;
        ghost.transform.position = center;
        ghost.transform.rotation = Quaternion.Euler(0f, 0f, DirectionUtil.ToAngle(dir));

        bool showIO = hand == ItemType.BurnerInserter;
        takeMarker.enabled = showIO;
        putMarker.enabled = showIO;
        if (showIO)
        {
            Vector2Int forward = DirectionUtil.ToVector(dir);
            takeMarker.transform.position = MapManager.CellCenter(origin - forward);
            putMarker.transform.position = MapManager.CellCenter(origin + forward);
            putMarker.transform.rotation = ghost.transform.rotation;
        }

        bool canPlace = MapManager.Instance.CanPlace(origin, entry.size) &&
                        Vector2.Distance(transform.position, center) <= buildRange;
        ghost.color = canPlace ? okColor : badColor;

        if (Input.GetKeyDown(KeyCode.R) && entry.rotatable)
        {
            dir = DirectionUtil.RotateCW(dir);
        }

        if (Input.GetKeyDown(KeyCode.Q) || Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1))
        {
            if (Input.GetKeyDown(KeyCode.Escape)) PauseMenu.EscFrame = Time.frameCount;
            ClearHand();
            return;
        }

        if (!overUI && Input.GetMouseButtonDown(0) && !canPlace)
        {
            SoundManager.Instance.Play(SoundManager.Instance.error, 0.5f);
        }

        if (!overUI && Input.GetMouseButton(0) && canPlace && origin != lastOrigin)
        {
            if (!PickUpPiles(origin, entry.size)) return;

            inventory.Remove(hand, 1);
            BuildingCatalog.Instance.Spawn(entry.prefab, origin, entry.size, dir);
            SoundManager.Instance.Play(SoundManager.Instance.place, 0.7f);
            MissionManager.Instance.Report(ObjectiveType.Place, hand, 1);
            lastOrigin = origin;

            if (inventory.Count(hand) == 0)
            {
                ClearHand();
            }
        }
    }

    private void ClickBuilding(Vector2Int cell)
    {
        Building b = MapManager.Instance.GetBuilding(cell);
        if (b == null) return;
        if (Vector2.Distance(transform.position, b.transform.position) > buildRange) return;

        if (b is ItemPile)
        {
            ((ItemPile)b).PickUpAll(inventory);
            SoundManager.Instance.Play(SoundManager.Instance.pickUp);
        }
        else BuildingWindow.Instance.Open(b);
    }

    private bool PickUpPiles(Vector2Int origin, Vector2Int size)
    {
        bool clear = true;
        for (int x = origin.x; x < origin.x + size.x; x++)
        {
            for (int y = origin.y; y < origin.y + size.y; y++)
            {
                Building b = MapManager.Instance.GetBuilding(new Vector2Int(x, y));
                if (b is ItemPile)
                {
                    ItemPile pile = (ItemPile)b;
                    pile.PickUpAll(inventory);
                    if (pile != null && MapManager.Instance.GetBuilding(new Vector2Int(x, y)) == pile) clear = false;
                }
            }
        }
        return clear;
    }
}
