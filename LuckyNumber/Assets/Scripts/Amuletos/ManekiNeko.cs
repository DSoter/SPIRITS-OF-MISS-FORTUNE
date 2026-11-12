using UnityEngine;

public class ManekiNeko : Amulet
{
    public new amuletType Tipo = amuletType.Neko;
    public override int ActivateIntIntPasive(int coins) {
        return coins + NumberOfStacks;
    }
}
