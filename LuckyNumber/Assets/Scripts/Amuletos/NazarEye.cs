using UnityEngine;
using static Amulet;

public class NazarEye : Amulet
{
    private CharacterAbilityManager abilityManager;
    public new amuletType Tipo = amuletType.NazarEye;
    public override void Activate()
    {
        base.IsObtained();
        if (abilityManager == null)
        {
            abilityManager = FindAnyObjectByType<CharacterAbilityManager>();
        }
        abilityManager.ShieldEquiped = 0;
        abilityManager.ShieldEquiped = NumberOfStacks;
    }
}
