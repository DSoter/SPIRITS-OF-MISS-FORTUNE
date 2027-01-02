using UnityEngine;

[CreateAssetMenu(fileName = "HorseshoeData", menuName = "Scriptable Objects/AmuletData/HorseshoeData")]
public class HorseshoeData : AmuletData
{
    [Space(5)]

    [Header("Horseshoe")]
    [Tooltip("Shape, damage and hitbox of the attack.")]
    [SerializeField] private BaseDamageAbility attack;
    [Tooltip("The tiles are marked every this many turns, and the attack comes on the next one.")]
    [SerializeField, Min(2)] private int turns = 7;

    public BaseDamageAbility Attack
    {
        get { return attack; }
    }

    public int Turns
    {
        get { return turns; }
    }

    public override Amulet CreateInstance()
    {
        return new Horseshoe(this);
    }
}
