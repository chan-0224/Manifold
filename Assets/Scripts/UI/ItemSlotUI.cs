using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemSlotUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
    IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
{
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI countText;
    [SerializeField] private Button button;

    private ItemStack current;
    private int index;
    private Action<int> onClick;
    private Action<int> onDrop;
    private bool inventorySlot;
    private bool draggable = true;

    public void Setup(int index, Action<int> onClick, Action<int> onDrop, bool inventorySlot)
    {
        this.index = index;
        this.onClick = onClick;
        this.onDrop = onDrop;
        this.inventorySlot = inventorySlot;
        button.onClick.AddListener(OnClick);
    }

    public void SetDraggable(bool on)
    {
        draggable = on;
    }

    private void OnClick()
    {
        SoundManager.Instance.Play(SoundManager.Instance.click, 0.6f);
        onClick?.Invoke(index);
    }

    public void Show(ItemStack stack)
    {
        current = stack;

        if (stack == null || stack.IsEmpty)
        {
            icon.enabled = false;
            countText.text = "";
            return;
        }

        icon.sprite = ItemDatabase.Instance.GetIcon(stack.type);
        icon.enabled = true;
        countText.text = stack.count.ToString();
    }

    public void ShowSingle(ItemType type)
    {
        if (type == ItemType.None) current = null;
        else current = new ItemStack(type, 1);
        icon.enabled = type != ItemType.None;
        if (icon.enabled) icon.sprite = ItemDatabase.Instance.GetIcon(type);
        countText.text = "";
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!draggable) return;
        DragManager.Instance.Begin(current, inventorySlot, eventData.button == PointerEventData.InputButton.Right);
    }

    public void OnDrag(PointerEventData eventData)
    {
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        DragManager.Instance.End();
    }

    public void OnDrop(PointerEventData eventData)
    {
        onDrop?.Invoke(index);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (DragManager.Instance.Dragging) return;
        if (current != null && !current.IsEmpty) Tooltip.Instance.Show(ItemDatabase.Instance.GetName(current.type));
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Tooltip.Instance.Hide();
    }
}
