using UnityEngine;

public class Clover : Amulet
{
    private CharacterAbilityManager abilityManager;
    public new amuletType Tipo = amuletType.Clover;
    public override void IsObtained()
    {
        base.IsObtained();
        if (abilityManager == null)
        {
            abilityManager = FindAnyObjectByType<CharacterAbilityManager>();
        }
        abilityManager.Heal(4);
    }
}