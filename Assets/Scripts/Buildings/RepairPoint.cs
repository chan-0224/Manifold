using UnityEngine;

public class RepairPoint : Building
{
    [SerializeField] private Vector2Int startOrigin;
    [SerializeField] private Vector2Int size = new Vector2Int(3, 3);

    public override string DisplayName => "수리 지점";
    public override string InfoText
    {
        get
        {
            if (MissionManager.Instance == null) return "";
            return MissionManager.Instance.DeliveryText();
        }
    }
    public override bool CanDeconstruct => false;

    private void Start()
    {
        Init(startOrigin, size, Direction.Up);
        MapManager.Instance.SetArea(startOrigin, size, this);
        TickManager.Instance.Register(this);
    }

    public override bool CanAccept(ItemType item)
    {
        return MissionManager.Instance != null && MissionManager.Instance.NeedsDelivery(item);
    }

    public override void Insert(ItemType item)
    {
        MissionManager.Instance.Report(ObjectiveType.Deliver, item, 1);
    }

    public override void OnTick()
    {
    }
}
