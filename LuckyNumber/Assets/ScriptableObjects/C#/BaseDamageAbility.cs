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
   
    [Serializable]
    public struct TileAffected
    {
        public float coordX;
        public float coordY;
        public float coordZ;
        public int damagePoint;
    }
}
