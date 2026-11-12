using UnityEngine;

public class LadyBug : Amulet
{
    public amuletType Tipo = amuletType.Ladybug;
    private CharacterAbilityManager abilityManager;
    public override void IsObtained()
    {
        base.IsObtained();
        if (abilityManager == null)
        {
            abilityManager = FindAnyObjectByType<CharacterAbilityManager>();
        }
        abilityManager.AddMaxHealth(1);
    }
    public override void IsLost(int numberOfStacks)
    {
        base.IsObtained();
        abilityManager.AddMaxHealth(-numberOfStacks);
    }
}
