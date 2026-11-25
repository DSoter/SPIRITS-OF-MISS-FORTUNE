using UnityEngine;

[CreateAssetMenu(fileName = "LadybugData", menuName = "Scriptable Objects/AmuletData/LadybugData")]
public class LadybugData : AmuletData
{
    [Space(5)]

    [Header("Ladybug")]
    [SerializeField] private int heartsAmount = 1;

    public int HeartAmount
    {
        get
        {
            return heartsAmount;
        }
    }

    public override Amulet CreateInstance()
    {
        return new LadyBug(this);
    }
}
