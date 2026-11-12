using UnityEngine;

public class ManekiNeko : Amulet
{
   public override int ActivateIntIntPasive(int coins) {
        return coins + NumberOfStacks;
    }
}
