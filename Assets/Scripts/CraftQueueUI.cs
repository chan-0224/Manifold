using System.Collections.Generic;
using UnityEngine;

public class CraftQueueUI : MonoBehaviour
{
    [SerializeField] private CraftingQueue craftingQueue;
    [SerializeField] private QueueItemUI itemPrefab;
    [SerializeField] private Transform itemParent;

    private List<QueueItemUI> items = new List<QueueItemUI>();

    private void Start()
    {
        craftingQueue.OnChanged += Rebuild;
        Rebuild();
    }

    private void Rebuild()
    {
        for (int i = 0; i < items.Count; i++)
            Destroy(items[i].gameObject);
        items.Clear();
        for (int i = 0; i < craftingQueue.queue.Count; i++)
        {
            var item = Instantiate(itemPrefab, itemParent);
            item.Setup(i, craftingQueue.queue[i], craftingQueue);
            items.Add(item);
        }
    }

    private void Update()
    {
        if (items.Count > 0) items[0].SetProgress(craftingQueue.progress);
    }
}
