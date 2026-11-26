using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private ItemSlotUI slotPrefab;
    [SerializeField] private Transform slotParent;

    private ItemSlotUI[] slotUIs;

    private void Start()
    {
        slotUIs = new ItemSlotUI[Inventory.SlotCount];
        
        for (int i = 0; i < slotUIs.Length; i++)
            slotUIs[i] = Instantiate(slotPrefab, slotParent).GetComponent<ItemSlotUI>();
        
        inventory.OnChanged += Refresh;
        Refresh();
    }

    private void Refresh()
    {
        for (int i = 0; i < slotUIs.Length; i++)
            slotUIs[i].Show(inventory.slots[i]);
    }
}
