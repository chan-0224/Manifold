using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemSlotUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI countText;

    public void Show(ItemStack stack)
    {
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
}
