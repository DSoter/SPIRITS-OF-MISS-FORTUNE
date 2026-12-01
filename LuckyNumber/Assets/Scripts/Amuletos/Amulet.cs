public abstract class Amulet
{
    public AmuletData Data
    {
        get;
        protected set;
    }

    protected int stacks = 0;                                 
    public int Stacks { get { return stacks; } }            

    public abstract string Info { get; }                    

    public Amulet(AmuletData data)
    {
        Data = data;
        Earn();
    }

    public virtual void Earn()
    {
        stacks++;
    }

    public virtual void Lose()
    {
        stacks--;
    }

    public virtual void Unequip()
    {

    }
}
