using UnityEngine;

public class Clover : Amulet
{
    private void Awake()
    {
        tipo = AmuletType.Clover;
    }
    public override void IsObtained()
    {
        base.IsObtained();
        GameManager.Instance.characterAbilityManager.Heal(4);
    }
}