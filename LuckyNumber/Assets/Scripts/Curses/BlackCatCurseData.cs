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

    [Tooltip("Dibujo que cruza, mirando a la derecha. De una casilla, no el icono grande.")]
    [SerializeField] private Sprite sprite;
    [SerializeField, Min(0.01f)] private float secondsPerTile = 0.06f;

    public int Damage => damage;
    public int StolenKarma => stolenKarma;
    public int Reach => reach;
    public Sprite Sprite => sprite;
    public float SecondsPerTile => secondsPerTile;

    public override Amulet CreateInstance() => new BlackCatCurse(this);
}
