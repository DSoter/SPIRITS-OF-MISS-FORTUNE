using UnityEngine;

public class ManekiNeko : Amulet
{
    private void Awake()
    {
        tipo = AmuletType.Neko;
    }

    public override int ActivatePasive(int coins) {
        return coins + NumberOfStacks;
    }
}
