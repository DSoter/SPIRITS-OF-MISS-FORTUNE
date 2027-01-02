using UnityEngine;

[CreateAssetMenu(fileName = "ScarecrowCurseData", menuName = "Scriptable Objects/CurseData/Scarecrow")]
public class ScarecrowCurseData : CurseData
{
    [Space(5)]

    [Header("Scarecrow")]
    [SerializeField] private Enemy crowPrefab;
    [SerializeField, Min(1)] private int crows = 2;
    [Tooltip("Distancia al jugador a la que aparecen. Si no caben, más cerca.")]
    [SerializeField, Min(2)] private int radius = 6;

    public Enemy CrowPrefab => crowPrefab;
    public int Crows => crows;
    public int Radius => radius;

    public override Amulet CreateInstance() => new ScarecrowCurse(this);
}
