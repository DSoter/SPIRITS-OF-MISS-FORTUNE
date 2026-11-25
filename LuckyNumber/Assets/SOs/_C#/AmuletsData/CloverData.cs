using UnityEngine;

[CreateAssetMenu(fileName = "CloverData", menuName = "Scriptable Objects/AmuletData/CloverData")]
public class CloverData : AmuletData
{
    [Space(5)]

    [Header("Clover")]
    [SerializeField] private int baseHeal = 4;

    public int BaseHeal {
        get { return baseHeal; }
    }

    public override Amulet CreateInstance()
    {
        return new Clover(this);
    }
}
