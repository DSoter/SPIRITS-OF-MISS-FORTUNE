using UnityEngine;

public class TimerAttack : MonoBehaviour
{
    [SerializeField] private int numberOfTurns;
    public BaseDamageAbility.TileAffected[] tilesAffected { get; set; }
    public GameObject attackHitbox { get; }

}
