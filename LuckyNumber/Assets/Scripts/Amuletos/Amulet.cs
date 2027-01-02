using System;
using System.Collections;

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

    // For those that act by themselves every few turns
    public virtual IEnumerator OnPlayerActed() { yield break; }
    public virtual void OnTurnEnded(MovingPlayer player) { }

    // Forgets the tiles marked for the next turn, like when the floor changes
    public virtual void CancelPrepared() { }

    // For testing: what it is counting is about to finish
    public virtual void Hurry() { }

    protected void UpdateInfo()
    {
        StacksChanged?.Invoke();
    }
}
