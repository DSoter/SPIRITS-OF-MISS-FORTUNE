using UnityEngine;

public class LadyBug : Amulet
{
    public override string Info => $"{Data.Name}: \n" +
        $"{Stacks} extra hearts gained.";

    public LadyBug(LadybugData data) : base(data)
    {

    }

    public override void Earn()
    {
        base.Earn();

        GameManager.Instance.characterAbilityManager.AddMaxHealth(1);
    }

    public override void Lose()
    {
        base.Lose();

        GameManager.Instance.characterAbilityManager.DecreaseMaxHealth(1);
    }

}
