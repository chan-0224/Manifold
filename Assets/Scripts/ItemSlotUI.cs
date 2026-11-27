using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemSlotUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI countText;

    private ItemStack current;
    
    public void Show(ItemStack stack)
    {
        current = stack;
        
        if (stack.IsEmpty)
        {
            icon.enabled = false;
            countText.text = "";
            return;
        }
        else
        {
            icon.sprite = ItemDatabase.Instance.GetIcon(stack.type);
            icon.enabled = true;
        }

        countText.text = stack.count.ToString();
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

