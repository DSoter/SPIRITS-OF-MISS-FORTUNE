using System;
using UnityEngine;

[CreateAssetMenu(fileName = "BaseDamageAbility", menuName = "Scriptable Objects/BaseDamageAbility")]
public class BaseDamageAbility : ScriptableObject
{
    public string abilityName;
    public GameObject attackHitbox;
    public int baseDamage;
    public TileAffected[] tilesAffected;
    public int[] posibleFaces;
    public GameObject attackAnimation; //si esto es none no rotará, si se añade algo si rotará
    public float attackDuration;

    [SerializeField]
    private Sprite icon;
    public Sprite Icon
    {
        get { return icon; }
    }

    [Serializable]
    public struct TileAffected
    {
        public float coordX;
        public float coordY;
        public float coordZ;
        public int damagePoint;
    }
}
