using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemSlotUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI countText;
    [SerializeField] private Button button;

    private ItemStack current;
    private int index;
    private Action<int> onClick;

    public void Setup(int index, Action<int> onClick)
    {
        this.index = index;
        this.onClick = onClick;
        button.onClick.AddListener(OnClick);
    }

    private void OnClick()
    {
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
        current = type == ItemType.None ? null : new ItemStack { type = type, count = 1 };
        icon.enabled = type != ItemType.None;
        if (icon.enabled) icon.sprite = ItemDatabase.Instance.GetIcon(type);
        countText.text = "";
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (current != null && !current.IsEmpty) Tooltip.Instance.Show(ItemDatabase.Instance.GetName(current.type));
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Tooltip.Instance.Hide();
    }
}
