using System;

public abstract class Amulet
{
    public AmuletData Data
    {
        get;
        protected set;
    }

    protected int stacks = 0;                                 
    public int Stacks { get { return stacks; } }            

    // The number on its icon
    public virtual int Counter => stacks;

    public abstract string Info { get; }

    public event Action StacksChanged;
    public event Action Unequipped;


    public Amulet(AmuletData data)
    {
        Data = data;
        Earn();
    }

    public virtual void Earn()
    {
        stacks++;
        StacksChanged?.Invoke();
    }

    public virtual void Lose()
    {
        stacks--;
        StacksChanged?.Invoke();
    }

    public virtual void Unequip()
    {
        Unequipped?.Invoke();
    }

    protected void UpdateInfo()
    {
        StacksChanged?.Invoke();
    }
}
