using UnityEngine;

[CreateAssetMenu(fileName = "PianoCurseData", menuName = "Scriptable Objects/CurseData/Piano")]
public class PianoCurseData : CurseData
{
    [Space(5)]

    [Header("Piano")]
    [SerializeField, Min(0)] private int damage = 2;
    public int Damage => damage;

    public override Amulet CreateInstance() => new PianoCurse(this);
}
