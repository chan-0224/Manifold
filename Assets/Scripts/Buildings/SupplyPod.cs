using UnityEngine;

public class SupplyPod : Chest
{
    [SerializeField] private Vector2Int startOrigin;
    [SerializeField] private ItemStack[] startItems;

    public override string DisplayName => "비상 보급 포드";
    public override bool CanDeconstruct => false;

    private void Start()
    {
        Init(startOrigin, Vector2Int.one, Direction.Up);
        MapManager.Instance.SetArea(startOrigin, Vector2Int.one, this);
        TickManager.Instance.Register(this);

        foreach (var stack in startItems)
        {
            for (int i = 0; i < stack.count; i++) Insert(stack.type);
        }
    }

    public override bool CanAccept(ItemType item)
    {
        return false;
    }
}
