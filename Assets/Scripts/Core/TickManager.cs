using System.Collections.Generic;
using UnityEngine;

public class TickManager : MonoBehaviour
{
    public static TickManager Instance;

    [SerializeField] private float tickInterval = 0.25f;

    private List<Building> buildings = new List<Building>();
    private List<Building> toRemove = new List<Building>();
    private List<Building> toAdd = new List<Building>();
    private float timer;

    private void Awake()
    {
        Instance = this;
    }

    public void Register(Building b)
    {
        toAdd.Add(b);
    }

    public void Unregister(Building b)
    {
        toRemove.Add(b);
    }

    private void Update()
    {
        timer += Time.deltaTime;
        while (timer >= tickInterval)
        {
            timer -= tickInterval;
            RunTick();
        }
    }

    private void RunTick()
    {
        for (int i = 0; i < toRemove.Count; i++)
        {
            buildings.Remove(toRemove[i]);
            toAdd.Remove(toRemove[i]);
        }
        toRemove.Clear();

        buildings.AddRange(toAdd);
        toAdd.Clear();

        for (int phase = 0; phase <= 1; phase++)
        {
            foreach (var b in buildings)
            {
                if (b.Phase == phase) b.OnTick();
            }
        }

        foreach (var b in buildings)
        {
            if (b is Belt) ((Belt)b).ResetMoved();
        }
        foreach (var b in buildings)
        {
            if (b is Belt) ((Belt)b).Step();
        }
    }
}
