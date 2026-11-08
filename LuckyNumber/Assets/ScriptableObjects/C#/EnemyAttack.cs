using UnityEngine;

[CreateAssetMenu(fileName = "EnemyAttack", menuName = "Scriptable Objects/EnemyAttack")]
public class EnemyAttack : ScriptableObject
{
    [SerializeField] BaseDamageAbility.TileAffected[] tileAffecteds;
    public BaseDamageAbility.TileAffected[] TileAffecteds { get { return tileAffecteds; } }
    public GameObject attackHitbox;
    public GameObject attackAnimation; //si esto es none no rotará, si se añade algo si rotará
}
