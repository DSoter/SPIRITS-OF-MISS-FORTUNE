using System.Runtime.CompilerServices;

public class ManekiNeko : Amulet
{
    private Modifier myModifier;
    private ManekiNekoData nekoData;

    public override string Info => $"{Data.Name}: \n" +
        $"Gain {Stacks * nekoData.ExtraKarmaPercentaje}% extra karma.";

    public ManekiNeko(ManekiNekoData data) : base(data)
    {
        nekoData = data;
    }

    public override void Earn()
    {
        base.Earn();                                                                        // The base method updates the number of stacks.

        nekoData = (ManekiNekoData) Data;

        if(myModifier == null)                                                              // If it's the first Maneki Neko, add its Modifier to the CharacterAbilityManager
        {
            myModifier = GameManager.Instance.characterAbilityManager.AddKarmaModifier(
                ModifierType.Mult,
                1 + Stacks * nekoData.ExtraKarmaPercentaje/100
            );
        }
        else                                                                                // If it's not the first Maneki Neko, just update the value of its Modifier.
        {
            myModifier.amount = 1 + Stacks * nekoData.ExtraKarmaPercentaje / 100;
        }

    }

    public override void Lose()
    {
        base.Lose();                                                                        // The base method updates the number of stacks.

        myModifier.amount = 1 + Stacks * nekoData.ExtraKarmaPercentaje / 100;               // Update the value of the Modifier with the updated stacks.
    }

    public override void Unequip()
    {
        base.Unequip();

        GameManager.Instance.characterAbilityManager.RemoveKarmaModifier(myModifier);
    }
}
