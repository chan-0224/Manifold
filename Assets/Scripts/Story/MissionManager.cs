using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MissionManager : MonoBehaviour
{
    public static MissionManager Instance;

    [SerializeField] private Mission[] missions;
    [SerializeField] private Inventory inventory;

    private int index;
    private bool finishing;

    public event Action OnChanged;

    public Mission Current
    {
        get
        {
            if (index < missions.Length) return missions[index];
            return null;
        }
    }
    public int Index => index;
    public int Count => missions.Length;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        foreach (var mission in missions)
        {
            foreach (var obj in mission.objectives)
            {
                obj.current = 0;
                obj.done = false;
            }
        }

        inventory.OnChanged += Refresh;
        StartMission();
    }

    private void StartMission()
    {
        DialogueManager.Instance.SetGlitch(1f - index / (float)Mathf.Max(1, missions.Length - 1));
        Refresh();
        DialogueManager.Instance.Show(Current.intro, null);
    }

    public bool IsActive(Mission m, int i)
    {
        if (!m.sequential) return true;
        for (int k = 0; k < m.objectives.Length; k++)
        {
            if (!m.objectives[k].done) return k == i;
        }
        return false;
    }

    public void Report(ObjectiveType type, ItemType item, int amount)
    {
        Mission m = Current;
        if (m == null) return;

        for (int i = 0; i < m.objectives.Length; i++)
        {
            Objective obj = m.objectives[i];
            if (obj.done || !IsActive(m, i)) continue;
            if (obj.type == type && obj.item == item)
            {
                obj.current = Mathf.Min(obj.required, obj.current + amount);
                break;
            }
        }

        Refresh();
    }

    private void Refresh()
    {
        Mission m = Current;
        if (m == null) return;

        bool changed = true;
        while (changed)
        {
            changed = false;
            for (int i = 0; i < m.objectives.Length; i++)
            {
                Objective obj = m.objectives[i];
                if (obj.done || !IsActive(m, i)) continue;

                if (obj.type == ObjectiveType.Have)
                    obj.current = Mathf.Min(obj.required, inventory.Count(obj.item));

                if (obj.current >= obj.required)
                {
                    obj.done = true;
                    changed = true;
                }
            }
        }

        OnChanged?.Invoke();
        CheckComplete();
    }

    public bool NeedsDelivery(ItemType item)
    {
        Mission m = Current;
        if (m == null) return false;

        for (int i = 0; i < m.objectives.Length; i++)
        {
            Objective obj = m.objectives[i];
            if (obj.type == ObjectiveType.Deliver && obj.item == item && !obj.done && IsActive(m, i)) return true;
        }
        return false;
    }

    public string DeliveryText()
    {
        Mission m = Current;
        if (m == null) return "";

        string text = "";
        foreach (var obj in m.objectives)
        {
            if (obj.type != ObjectiveType.Deliver) continue;
            text += ItemDatabase.Instance.GetName(obj.item) + "  " + obj.current + " / " + obj.required + "\n";
        }
        if (text == "") return "납품할 거 없음";
        return "납품\n" + text.TrimEnd();
    }

    private void CheckComplete()
    {
        Mission m = Current;
        if (m == null || finishing) return;

        foreach (var obj in m.objectives)
        {
            if (!obj.done) return;
        }

        finishing = true;
        SoundManager.Instance.Play(SoundManager.Instance.mission);
        DialogueManager.Instance.Show(m.outro, NextMission);
    }

    private void NextMission()
    {
        finishing = false;
        index++;

        if (index >= missions.Length)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("Ending");
            return;
        }

        StartMission();
    }
}
