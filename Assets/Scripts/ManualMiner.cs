using UnityEngine;
using System.Collections.Generic;
public class ManualMiner : MonoBehaviour
{
    [SerializeField] private float mineTime = 1f;
    [SerializeField] private float reach = 2.5f;

    private float timer;
    private Vector2Int targetCell;
    private Dictionary<OreType, int> mined = new Dictionary<OreType, int>();

    private void Update()
    {
        if (!Input.GetMouseButton(1))
        {
            timer = 0;
            return;
        }
        
        Vector3 world = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2Int cell = MapManager.WorldToCell(world);

        if (cell != targetCell)
        {
            timer = 0;
            targetCell = cell;
        }
        
        OreType ore = MapManager.Instance.GetOre(cell);
        if (ore == OreType.None || Vector2.Distance(transform.position, MapManager.CellCenter(cell)) > reach)
        {
            return;
        }
        
        timer += Time.deltaTime;
        
        if (timer > mineTime)
        {
            timer = 0;
            if (!mined.ContainsKey(ore)) mined[ore] = 0;
            mined[ore]++;
            Debug.Log(ore + " " + mined[ore] + "개");
        }
    }
}
