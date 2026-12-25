using System;
using UnityEngine;

public class DamageAbility : Ability
{
    public GameObject attackHitbox { get; }
    [SerializeField] GameObject emptyObject;
    public int damage { get; set; }
    public BaseDamageAbility.TileAffected[] tilesAffected { get; set; }
    public GameObject attackAnimation { get; set; } //si esto es none no rotará, si se añade algo si rotará
    public float attackDuration {  get; set; }
    public Sprite Icon { get; }
    public DamageAbility(BaseDamageAbility data, int[] faces) : base(data.abilityName, faces, Ability.Type.Damage)
    {
        this.damage = data.baseDamage;
        this.attackHitbox = data.attackHitbox;
        this.tilesAffected = data.tilesAffected;// (1.0, 0.0, 0.0) seria en la casilla que mira, -1, 0, 0 en la de detras, 
        this.attackAnimation = data.attackAnimation;
        this.attackDuration = data.attackDuration;
        this.Icon = data.Icon;
        //1.0, -1, 0; 1, 0 , 0; 1, 1, 1, da tres casillas generando una linea que ocupa diagonal del jugador, casilla enfrente, diagonal del jugador.
    }

    //public override void ExecuteAbility(Vector3 playerPosition, Vector3 attackDirection)
    //{
    //    Transform parent =  Instantiate(emptyObject, playerPosition, Quaternion.identity).transform;
    //    GameObject attack = Instantiate(attackHitbox, playerPosition, Quaternion.identity, parent);
    //    Vector3 rotationVector = new Vector3(0, 0, attackDirection.y * (-90) + (90 + attackDirection.x * (-90)));
    //    parent.Rotate(rotationVector);

    //}
}
