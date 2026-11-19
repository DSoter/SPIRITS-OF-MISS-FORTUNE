public class NazarEye : Amulet
{
    private CharacterAbilityManager abilityManager;

    private void Awake()
    {
        tipo = AmuletType.NazarEye;
    }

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
