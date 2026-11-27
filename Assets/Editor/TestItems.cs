using UnityEditor;
using UnityEngine;

public static class TestItems
{
    [MenuItem("Manifold/테스트 아이템 넣기")]
    private static void Give()
    {
        if (!Application.isPlaying)
        {
            Debug.Log("플레이 중에만 됨");
            return;
        }

        Inventory inv = Object.FindAnyObjectByType<Inventory>();
        inv.Add(ItemType.StoneFurnace, 5);
        inv.Add(ItemType.BurnerDrill, 5);
        inv.Add(ItemType.Coal, 50);
        inv.Add(ItemType.IronOre, 50);
        inv.Add(ItemType.CopperOre, 50);
        inv.Add(ItemType.IronPlate, 50);
    }
}
