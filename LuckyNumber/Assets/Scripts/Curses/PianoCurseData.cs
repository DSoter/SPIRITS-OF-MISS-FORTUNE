using UnityEngine;

[CreateAssetMenu(fileName = "PianoCurseData", menuName = "Scriptable Objects/CurseData/Piano")]
public class PianoCurseData : CurseData
{
    [Space(5)]

    [Header("Piano")]
    [SerializeField, Min(0)] private int damage = 2;
    [Tooltip("Dibujo que cae. De una casilla, no el icono grande.")]
    [SerializeField] private Sprite sprite;
    [SerializeField, Min(0.05f)] private float fallSeconds = 0.22f;
    [Tooltip("Lo que se queda quieto en el suelo después del golpe.")]
    [SerializeField, Min(0f)] private float restSeconds = 0.35f;

    public int Damage => damage;
    public Sprite Sprite => sprite;
    public float FallSeconds => fallSeconds;
    public float RestSeconds => restSeconds;

    public override Amulet CreateInstance() => new PianoCurse(this);
}
