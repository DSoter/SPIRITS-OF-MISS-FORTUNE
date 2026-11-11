using UnityEngine;

public class Clover : Amulet
{
    private CharacterAbilityManager abilityManager;
    public override void Activate()
    {
        if (abilityManager == null)
        {
            abilityManager = FindAnyObjectByType<CharacterAbilityManager>();
        }
        abilityManager.Heal(1);
        base.Activate();
    }
}