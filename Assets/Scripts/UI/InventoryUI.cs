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
            slotUIs[i] = Instantiate(slotPrefab, slotParent);
            slotUIs[i].Setup(i, OnSlotClicked, OnSlotDropped, true);
        }

        inventory.OnChanged += Refresh;
        Refresh();
    }

    private void Refresh()
    {
        for (int i = 0; i < slotUIs.Length; i++)
            slotUIs[i].Show(inventory.slots[i]);
    }

    private void OnSlotClicked(int index)
    {
        if (BuildingWindow.Instance != null && BuildingWindow.Instance.IsOpen &&
            BuildingWindow.Instance.HandleInventoryClick(index)) return;

        ItemStack stack = inventory.slots[index];
        if (!stack.IsEmpty)
            buildController.SetHand(stack.type);
    }

    private void OnSlotDropped(int index)
    {
        DragManager.Instance.DropOnInventorySlot(index);
    }
}
