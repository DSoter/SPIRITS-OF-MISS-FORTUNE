using UnityEngine;

public class Clover : Amulet
{
    public override string Info => $"{Data.Name}: \n" +
        $"Heals 4 hearts each time you pick one up.";

    public Clover(CloverData data) : base(data)
    {

    }

    public override void Earn()
    {
        base.Earn();

        GameManager.Instance.characterAbilityManager.Heal(4);
    }
}