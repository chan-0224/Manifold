using System.Collections.Generic;
using UnityEngine;

public abstract class Building : MonoBehaviour
{
    [SerializeField] protected Transform art;
    [SerializeField] private ItemType item;

    public Vector2Int Origin { get; private set; }
    public Vector2Int Size { get; private set; }
    public Direction Dir { get; private set; }
    public ItemType Item => item;

    public virtual void Init(Vector2Int origin, Vector2Int size, Direction dir)
    {
        Origin = origin;
        Size = size;
        Dir = dir;
        transform.position = MapManager.AreaCenter(origin, size);
        if (art != null) art.localRotation = Quaternion.Euler(0f, 0f, DirectionUtil.ToAngle(dir));
    }

    public virtual int Phase => 0;
    public abstract void OnTick();

    public virtual bool CanAccept(ItemType item)
    {
        return false;
    }

    public virtual bool CanAcceptManual(ItemType item)
    {
        return CanAccept(item);
    }

    public virtual void Insert(ItemType item) { }
    public virtual ItemType GetTakeable(ItemType filter)
    {
        return ItemType.None;
    }

    public virtual void Take(ItemType item) { }
    public virtual List<ItemStack> GetContents()
    {
        return new List<ItemStack>();
    }

    public virtual bool CanDeconstruct => true;

    public virtual string DisplayName => "";
    public virtual string InfoText => "";
    public virtual bool UsesFuel => false;
    public virtual float Fuel01 => 0f;
    public virtual ItemStack FuelSlot => null;
    public virtual bool HasWork => false;
    public virtual ItemStack[] InputSlots => new ItemStack[0];
    public virtual ItemStack OutputSlot => null;
    public virtual float Progress01 => 0f;
    public virtual bool HasFilter => false;
    public virtual bool HasRecipe => false;
    public virtual bool HasStorage => false;
    public virtual ItemStack[] StorageSlots => new ItemStack[0];

    protected virtual void OnDestroy()
    {
        if (TickManager.Instance != null) TickManager.Instance.Unregister(this);
    }
}
