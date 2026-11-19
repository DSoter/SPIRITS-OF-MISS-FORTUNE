using UnityEngine;

public class LadyBug : Amulet
{
    private CharacterAbilityManager abilityManager;

    private void Awake()
    {
        tipo = AmuletType.Ladybug;
    }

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
