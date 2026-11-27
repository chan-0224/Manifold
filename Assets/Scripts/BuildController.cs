using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BuildController : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private SpriteRenderer ghost;
    [SerializeField] private Image handIcon;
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
        if (hand == ItemType.None)
        {
            ghost.enabled = false;
            handIcon.enabled = false;
            return;
        }

        BuildingEntry entry = BuildingCatalog.Instance.Find(hand);

        handIcon.enabled = true;
        handIcon.rectTransform.position = (Vector2)Input.mousePosition + new Vector2(24f, -24f);

        Vector3 world = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2Int cell = MapManager.WorldToCell(world);
        Vector2Int origin = cell - (entry.size - Vector2Int.one) / 2;

        Vector3 center = MapManager.AreaCenter(origin, entry.size);

        ghost.enabled = true;
        ghost.sprite = entry.prefab.GetComponentInChildren<SpriteRenderer>().sprite;
        ghost.transform.position = center;
        ghost.transform.rotation = Quaternion.Euler(0f, 0f, DirectionUtil.ToAngle(dir));

        bool canPlace = MapManager.Instance.CanPlace(origin, entry.size) &&
                        Vector2.Distance(transform.position, center) <= buildRange;
        ghost.color = canPlace ? okColor : badColor;

        if (Input.GetKeyDown(KeyCode.R) && entry.rotatable)
        {
            dir = DirectionUtil.RotateCW(dir);
        }

        if (Input.GetKeyDown(KeyCode.Q) || Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1))
        {
            ClearHand();
            return;
        }

        if (!EventSystem.current.IsPointerOverGameObject() && Input.GetMouseButton(0) && canPlace && origin != lastOrigin)
        {
            inventory.Remove(hand, 1);
            BuildingCatalog.Instance.Spawn(entry.prefab, origin, entry.size, dir);
            lastOrigin = origin;

            if (inventory.Count(hand) == 0)
            {
                ClearHand();
            }
        }
    }
}
