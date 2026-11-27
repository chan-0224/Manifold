using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private BuildController buildController;
    [SerializeField] private ItemSlotUI slotPrefab;
    [SerializeField] private Transform slotParent;

    private ItemSlotUI[] slotUIs;

    private void Start()
    {
        slotUIs = new ItemSlotUI[Inventory.SlotCount];
        
        for (int i = 0; i < slotUIs.Length; i++)
        {
            slotUIs[i] = Instantiate(slotPrefab, slotParent).GetComponent<ItemSlotUI>();
            slotUIs[i].Setup(i, this);
        }
        
        inventory.OnChanged += Refresh;
        Refresh();
    }

    private void Refresh()
    {
        for (int i = 0; i < slotUIs.Length; i++)
            slotUIs[i].Show(inventory.slots[i]);
    }

    public void OnSlotClicked(int index)
    {
        ItemStack stack = inventory.slots[index];
        if (!stack.IsEmpty)
            buildController.SetHand(stack.type);
    }
}