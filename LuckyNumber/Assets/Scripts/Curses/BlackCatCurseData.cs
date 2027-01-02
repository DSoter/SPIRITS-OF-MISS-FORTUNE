using UnityEngine;

[CreateAssetMenu(fileName = "BlackCatCurseData", menuName = "Scriptable Objects/CurseData/BlackCat")]
public class BlackCatCurseData : CurseData
{
    [Space(5)]

    [Header("Black Cat")]
    [SerializeField, Min(0)] private int damage = 1;
    [Tooltip("Karma que se lleva si toca al jugador.")]
    [SerializeField, Min(0)] private int stolenKarma = 5;
    [Tooltip("Casillas que recorre a cada lado del jugador, si no hay muros.")]
    [SerializeField, Min(0)] private int reach = 5;

    public int Damage => damage;
    public int StolenKarma => stolenKarma;
    public int Reach => reach;

    public override Amulet CreateInstance() => new BlackCatCurse(this);
}
