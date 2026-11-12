using UnityEngine;

public class LadyBug : Amulet
{
    private CharacterAbilityManager abilityManager;
    public override void Activate()
    {
        if (abilityManager == null)
        {
            abilityManager = FindAnyObjectByType<CharacterAbilityManager>();
        }
        abilityManager.AddMaxHealth(1);
        base.Activate();
    }
}
