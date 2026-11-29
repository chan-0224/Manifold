using UnityEngine;
using UnityEngine.EventSystems;

public class DropArea : MonoBehaviour, IDropHandler
{
    [SerializeField] private bool inventoryArea;

    public void OnDrop(PointerEventData eventData)
    {
        if (inventoryArea) DragManager.Instance.DropOnInventory();
        else BuildingWindow.Instance.OnDropToBuilding();
    }
}
