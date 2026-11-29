using System.Collections.Generic;
using UnityEngine;

public class CraftQueueUI : MonoBehaviour
{
    [SerializeField] private CraftingQueue craftingQueue;
    [SerializeField] private QueueItemUI itemPrefab;
    [SerializeField] private Transform itemParent;
    [SerializeField] private int maxShown = 10;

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

        List<Recipe> queue = craftingQueue.queue;
        int start = 0;
        while (start < queue.Count && items.Count < maxShown)
        {
            int end = start;
            while (end + 1 < queue.Count && queue[end + 1] == queue[start]) end++;

            var item = Instantiate(itemPrefab, itemParent);
            item.Setup(end, queue[start], craftingQueue, end - start + 1);
            items.Add(item);

            start = end + 1;
        }
    }

    private void Update()
    {
        if (items.Count > 0) items[0].SetProgress(craftingQueue.progress);
    }
}
