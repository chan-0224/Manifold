using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemSlotUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI countText;

    // InventoryUI가 칸마다 이걸 불러서 그 칸 내용 보여줌
    public void Show(ItemStack stack)
    {
        // TODO 1: stack이 비어있으면(IsEmpty)
        //   - icon.enabled = false 로 아이콘 숨기기
        //   - countText.text 는 "" 로
        //   - return 으로 끝
        if (stack.IsEmpty)
        {
            icon.enabled = false;
            countText.text = "";
            return;
        }
        // TODO 2: 안 비었으면 아이콘 바꾸고 다시 켜기
        //   - icon.sprite 에 ItemDatabase.Instance.GetIcon(...) 넣기
        //   - icon.enabled = true
        else
        {
            icon.sprite = ItemDatabase.Instance.GetIcon(stack.type);
            icon.enabled = true;
        }
        // TODO 3: countText.text 에 개수 넣기 (int라서 ToString() 붙여야 글자가 됨)
        countText.text = stack.count.ToString();
    }
}
