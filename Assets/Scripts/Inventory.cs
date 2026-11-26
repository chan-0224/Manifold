using System;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public const int SlotCount = 30;
    public ItemStack[] slots = new ItemStack[SlotCount];

    // UI가 이거 구독해놓고 내용 바뀌면 다시 그림
    public event Action OnChanged;

    private void Awake()
    {
        // TODO 1: slots 칸마다 new ItemStack() 넣기
        //   배열만 만들면 안에 전부 null이라 slots[i].count 하는 순간 터짐
        for (int i = 0; i < SlotCount; i++)
        {
            slots[i] = new ItemStack();
        }
    }

    // 넣고 남은 개수 반환 (꽉 차서 못 넣은 만큼)
    public int Add(ItemType type, int amount)
    {
        // TODO 2: 같은 종류 들어있는 칸부터 채우기
        //   - slots 돌면서 type 같고 count < ItemStack.MaxStack 인 칸 찾기
        //   - 넣을 양 = Mathf.Min(amount, MaxStack - 그 칸 count)
        //   - 칸 count += 넣을 양, amount -= 넣을 양
        //   - amount 0 되면 반복 그만
        foreach (var slot in slots)
        {
            if (slot.type == type && slot.count < ItemStack.MaxStack)
            {
                int put = Mathf.Min(amount, ItemStack.MaxStack - slot.count);
                slot.count += put;
                amount -= put;
            }
            
            if (amount <= 0) break;
        }
        // TODO 3: 그래도 남았으면 빈 칸(IsEmpty)에 넣기
        //   - 빈 칸 type을 바꿔주고 나머진 위랑 같은 방식
        foreach (var slot in slots)
        {
            if (amount <= 0) break;
            if (slot.IsEmpty)
            {
                slot.type = type;
                int put = Mathf.Min(amount, ItemStack.MaxStack - slot.count);
                slot.count += put;
                amount -= put;
            }
        }
        // TODO 4: OnChanged?.Invoke(); 하고 남은 amount 반환
        OnChanged?.Invoke();
        return amount;
    }

    public int Count(ItemType type)
    {
        // TODO 5: type 같은 칸들 count 전부 더해서 반환
        int total = 0;
        foreach (var slot in slots)
        {
            if (slot.type == type) total += slot.count;
        }
        return total;
    }

    // 모자라면 하나도 안 빼고 false
    public bool Remove(ItemType type, int amount)
    {
        // TODO 6: Count(type) < amount 면 바로 return false
        if (Count(type) < amount) return false;
        // TODO 7: 뒤쪽 칸부터 빼기 (for를 i = SlotCount - 1 부터 거꾸로)
        //   - 뺄 양 = Mathf.Min(amount, 그 칸 count)
        //   - 칸 count 0 되면 type = ItemType.None 으로 비워주기
        for (int i = SlotCount - 1; i >= 0; i--)
        {
            if (slots[i].type != type) continue;
            int pop = Mathf.Min(amount, slots[i].count);
            slots[i].count -= pop;
            amount -= pop;
            if  (slots[i].count == 0) slots[i].type = ItemType.None;
        }
        // TODO 8: OnChanged?.Invoke(); return true;
        OnChanged?.Invoke();
        return true;
    }
}
