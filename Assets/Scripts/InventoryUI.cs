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
            slotUIs[i].Setup(i, OnSlotClicked);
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
        if (BuildingWindow.Instance != null && BuildingWindow.Instance.IsOpen)
        {
            BuildingWindow.Instance.InsertFromInventory(index);
            return;
        }

        ItemStack stack = inventory.slots[index];
        if (!stack.IsEmpty)
            buildController.SetHand(stack.type);
    }
}
