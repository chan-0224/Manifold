using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DragManager : MonoBehaviour
{
    public static DragManager Instance;

    [SerializeField] private Inventory inventory;
    [SerializeField] private RectTransform dragIcon;
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI countText;

    private ItemStack source;
    private int amount;
    private bool fromInventory;

    public bool Dragging => source != null;

    private void Awake()
    {
        Instance = this;
        dragIcon.gameObject.SetActive(false);
    }

    public void Begin(ItemStack stack, bool fromInventory, bool half)
    {
        if (stack == null || stack.IsEmpty) return;

        source = stack;
        this.fromInventory = fromInventory;
        amount = half ? (stack.count + 1) / 2 : stack.count;

        icon.sprite = ItemDatabase.Instance.GetIcon(stack.type);
        countText.text = amount.ToString();
        dragIcon.gameObject.SetActive(true);
        Tooltip.Instance.Hide();
    }

    private void Update()
    {
        if (Dragging) dragIcon.position = Input.mousePosition;
    }

    public void DropOnInventorySlot(int index)
    {
        if (!Dragging) return;

        ItemStack target = inventory.slots[index];
        if (target != source)
        {
            if (target.IsEmpty)
            {
                target.type = source.type;
                Move(target, amount);
            }
            else if (target.type == source.type)
            {
                Move(target, Mathf.Min(amount, ItemStack.MaxStack - target.count));
            }
            else if (fromInventory && amount == source.count)
            {
                ItemType type = target.type;
                int count = target.count;
                target.type = source.type;
                target.count = source.count;
                source.type = type;
                source.count = count;
            }
            inventory.NotifyChanged();
        }

        End();
    }

    public void DropOnInventory()
    {
        if (Dragging && !fromInventory)
        {
            int left = inventory.Add(source.type, amount);
            source.count -= amount - left;
        }
        End();
    }

    public void DropOnBuilding(Building b)
    {
        if (Dragging && fromInventory && b != null)
        {
            int moved = 0;
            while (moved < amount && b.CanAcceptManual(source.type))
            {
                b.Insert(source.type);
                moved++;
            }

            source.count -= moved;
            if (source.count <= 0) source.type = ItemType.None;
            inventory.NotifyChanged();
        }
        End();
    }

    private void Move(ItemStack target, int n)
    {
        target.count += n;
        source.count -= n;
        if (source.count <= 0 && fromInventory) source.type = ItemType.None;
    }

    public void End()
    {
        if (source != null) SoundManager.Instance.Play(SoundManager.Instance.drop, 0.6f);
        source = null;
        dragIcon.gameObject.SetActive(false);
    }
}
