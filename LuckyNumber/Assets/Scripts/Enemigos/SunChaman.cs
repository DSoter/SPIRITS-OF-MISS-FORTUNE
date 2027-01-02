using UnityEngine;
using System.Collections.Generic;

public class SunChaman : Enemy
{
    [SerializeField] float enemyAttackDuration;
    [SerializeField] float enemyMoveDuration;
    [SerializeField] EnemyAttack beamAttack;
    [SerializeField] EnemyAttack slashAttack;
    [SerializeField] int beamRange = 3;
    private Vector3 shootDirection;
    private Vector3 attackingDirection;

    private bool isCounterAttackLoaded = false;
    public enum ChamanState
    {
        Wait, Ready, Attacking, CounterAttacking
    }
    public ChamanState state = ChamanState.Wait;
    public override IEnumerable<GlossaryAttack> GlossaryAttacks()
    {
        yield return GlossaryAttack.FromTiles("Sun beam", beamAttack.TileAffecteds);
        yield return GlossaryAttack.FromTiles("Counter slash", slashAttack.TileAffecteds);
    }

    private void Awake()
    {
        base.enemyActionDuration = enemyAttackDuration;
        base.NosDespertamos();
    }
    public override float TakeTurn()
    {
        if (IsVeryFar()) { return 0; }
        switch (state)
        {
            case ChamanState.Wait:

                // Si el enemigo habia recibido daño del jugador, puede comenzar a preparar un ataque directamente
                if (isCounterAttackLoaded)
                {
                    isCounterAttackLoaded = false;
                    if (base.IsNextToPlayer())
                    {
                        
                        attackingDirection = DirectionToPlayer();
                        base.PrepareAttack(attackingDirection, slashAttack.TileAffecteds);
                        state = ChamanState.CounterAttacking;
                        return enemyAttackDuration;
                    }
                }

                state = ChamanState.Ready;

                return 0;
            case ChamanState.Ready:
                attackingDirection = StepTowardsPlayer();
                shootDirection = DirectionToShoot(3);
                if (shootDirection!= Vector3.zero)
                {
                    attackingDirection = shootDirection;
                    base.PrepareAttack(attackingDirection, beamAttack.TileAffecteds);
                    state = ChamanState.Attacking;
                    return enemyAttackDuration;
                }
                else
                {
                    state = ChamanState.Wait;
                    StartCoroutine(MoveOneTile(attackingDirection));
                    return enemyMoveDuration;
                }
            case ChamanState.Attacking:
                base.Attack(attackingDirection, beamAttack);
                state = ChamanState.Wait;
                return enemyAttackDuration;
            case ChamanState.CounterAttacking:
                base.Attack(attackingDirection, slashAttack);
                state = ChamanState.Wait;
                return enemyAttackDuration;
            default:
                return 0;
        }
    }

    private Vector3 DirectionToShoot(int attackRange)
    {
        Vector3 playerPosition = enemiesManager.PlayerReference.transform.position;

        float x = playerPosition.x - transform.position.x;
        float y = playerPosition.y - transform.position.y;
        
        if((x == 0 && Mathf.Abs(y) <= attackRange) || (y == 0 && Mathf.Abs(x) <= attackRange))
        {
            if (y / Mathf.Abs(y) == -1)
            {
                return Vector3.down;
            }
            if (y / Mathf.Abs(y) == 1)
            {
                return Vector3.up;
            }
            if (x / Mathf.Abs(x) == -1)
            {
                return Vector3.left;
            }
            if (x / Mathf.Abs(x) == 1)
            {
                return Vector3.right;
            }
        }
        return Vector3.zero;
    }

    public override void TakeDamage(int damage)
    {
        base.TakeDamage(damage);
        Debug.Log("Has pegado al chaman");
        isCounterAttackLoaded = true; // Prepara una flag para que al ejecutar su turno prepare un ataque directamente
    }
}
