using UnityEngine;

[CreateAssetMenu(fileName = "ManekiNekoData", menuName = "Scriptable Objects/AmuletData/ManekiNekoData")]
public class ManekiNekoData : AmuletData
{
    [Space(5)]

    [Header("ManekiNeko")]
    [SerializeField] private float extraKarmaPercentaje = 100;

    public float ExtraKarmaPercentaje
    {
        get { return extraKarmaPercentaje; }
    }

    public override Amulet CreateInstance()
    {
        return new ManekiNeko(this);
    }
}
