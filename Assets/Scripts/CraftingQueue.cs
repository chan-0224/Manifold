using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assemblies;

public class CraftingQueue : MonoBehaviour
{
    public const int MaxQueue = 5;

    public List<Recipe> queue = new List<Recipe>();
    public float progress;   // 맨 앞 거 얼마나 됐는지 0 ~ 1 (UI 진행바용)

    public event Action OnChanged;

    private Inventory inventory;
    private float timer;

    private void Awake()
    {
        inventory = GetComponent<Inventory>();
    }

    // 재료 다 있는지만 확인 (빼진 않음)
    public bool CanCraft(Recipe recipe)
    {
        // TODO 1: recipe.inputs 를 for로 돌면서
        //   inventory.Count(recipe.inputs[i]) 가 recipe.inputCounts[i] 보다 작으면 return false
        //   (inputs랑 inputCounts는 같은 번호끼리 짝 — 0번 재료가 0번 개수만큼 필요)
        for (int i = 0; i < recipe.inputs.Length; i++)
        {
            if (inventory.Count(recipe.inputs[i]) < recipe.inputCounts[i]) 
                return false;
        }
        // TODO 2: 반복 다 통과하면 return true
        return true;
    }

    // 제작 버튼 누르면 불림
    public void Enqueue(Recipe recipe)
    {
        // TODO 3: 대기열 꽉 찼거나(queue.Count >= MaxQueue) 재료 없으면(!CanCraft) 그냥 return
        if (queue.Count >= MaxQueue || !CanCraft(recipe)) return;
        // TODO 4: 재료 먼저 빼기 — inputs 돌면서 inventory.Remove(재료, 개수)
        //   (팩토리오도 누르는 순간 재료 빠짐. 나중에 취소하면 돌려줌)
        for (int i = 0; i < recipe.inputs.Length; i++)
        {
            inventory.Remove(recipe.inputs[i], recipe.inputCounts[i]);
        }
        // TODO 5: queue.Add(recipe); OnChanged?.Invoke();
        queue.Add(recipe);
        OnChanged?.Invoke();
    }

    // 대기열 칸 클릭하면 불림
    public void Cancel(int index)
    {
        // TODO 6: index 가 0보다 작거나 queue.Count 이상이면 return
        if (index < 0 || index >= queue.Count) return;
        // TODO 7: 그 레시피 재료 돌려주기 — inputs 돌면서 inventory.Add(재료, 개수)
        Recipe target = queue[index];
        for (int i = 0; i < target.inputs.Length; i++)
        {
            inventory.Add(target.inputs[i], target.inputCounts[i]);
        }
        // TODO 8: queue.RemoveAt(index);
        //   만들던 거(index 0)를 취소했으면 timer = 0 으로 처음부터
        queue.RemoveAt(index);
        if (index == 0) timer = 0f;
        // TODO 9: OnChanged?.Invoke();
        OnChanged?.Invoke();
    }

    private void Update()
    {
        // TODO 10: 대기열 비었으면 progress = 0 하고 return
        if (queue.Count == 0)
        {
            progress = 0f;
            return;
        }
        // TODO 11: 맨 앞 거(queue[0]) 만들기
        //   - timer += Time.deltaTime
        //   - progress = timer / queue[0].craftTime
        Recipe current = queue[0];
        timer += Time.deltaTime;
        progress = timer / current.craftTime;
        // TODO 12: timer 가 craftTime 넘으면 완성
        //   - inventory.Add(queue[0].output, queue[0].outputCount)
        //   - queue.RemoveAt(0), timer = 0
        //   - OnChanged?.Invoke();
        if (timer >= current.craftTime)
        {
            inventory.Add(current.output, current.outputCount);
            queue.RemoveAt(0);
            timer = 0f;
            progress = 0f;
            OnChanged?.Invoke();
        }
    }
}
