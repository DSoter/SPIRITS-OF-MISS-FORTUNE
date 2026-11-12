using UnityEngine;

public class Clover : Amulet
{
    private CharacterAbilityManager abilityManager;
    public new amuletType Tipo = amuletType.Clover;
    public override void Activate()
    {
        Debug.Log("Se ha activado el trebol");
        if (abilityManager == null)
        {
            abilityManager = FindAnyObjectByType<CharacterAbilityManager>();
        }
        abilityManager.Heal(1);
        base.Activate();
    }
}