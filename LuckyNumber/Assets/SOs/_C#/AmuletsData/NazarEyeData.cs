using UnityEngine;

[CreateAssetMenu(fileName = "NazarEyeData", menuName = "Scriptable Objects/AmuletData/NazarEyeData")]
public class NazarEyeData : AmuletData
{
    [Space(5)]

    [Header("NazarEye")]
    [SerializeField] private int damageMitigationPerStack = 1;

    public int DamageMitigationPerStack
    {
        get { return damageMitigationPerStack; }
    }

    [SerializeField] private int enemyDeathsBetweenActivation = 7;

    public int EnemyDeathsBetweenActivation 
    { 
        get { return enemyDeathsBetweenActivation; }
    }


    public override Amulet CreateInstance()
    {
        return new NazarEye(this);
    }
}
