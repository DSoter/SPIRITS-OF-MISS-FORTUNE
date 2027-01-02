using UnityEngine;
using System.Collections.Generic;

public class Skeleton : Enemy
{
    [SerializeField] float enemyAttackDuration;
    [SerializeField] float enemyMoveDuration;
    [SerializeField] EnemyAttack basicAttack;
    private Vector3 attackingDirection;

    private bool isCounterAttackLoaded = false;
    public enum SkeletonState
    {
        Wait, Ready, Attacking
    }
    public override IEnumerable<GlossaryAttack> GlossaryAttacks()
    {
        yield return GlossaryAttack.FromTiles("Slash", basicAttack.TileAffecteds);
    }

    private void Awake()
    {
        base.enemyActionDuration = enemyAttackDuration;
        base.NosDespertamos();
    }
    public SkeletonState state = SkeletonState.Wait;
    public override float TakeTurn()
    {
        if (IsVeryFar()) { return 0; }
        switch (state)
        {
            case SkeletonState.Wait:

                // Si el enemigo habia recibido daño del jugador, puede comenzar a preparar un ataque directamente
                if (isCounterAttackLoaded)
                {
                    if (base.IsNextToPlayer())
                    {
                        isCounterAttackLoaded = false;
                        attackingDirection = DirectionToPlayer();
                        base.PrepareAttack(attackingDirection, basicAttack.TileAffecteds);
                        state = SkeletonState.Attacking;
                        return enemyAttackDuration;
                    }
                }

                state = SkeletonState.Ready;

                return 0;
            case SkeletonState.Ready:
                attackingDirection = IsNextToPlayer() ? DirectionToPlayer() : StepTowardsPlayer();
                if (base.IsNextToPlayer())
                {
                    base.PrepareAttack(attackingDirection, basicAttack.TileAffecteds);
                    state = SkeletonState.Attacking;
                    return enemyAttackDuration;
                }
                else
                {
                    state = SkeletonState.Wait;
                    StartCoroutine(MoveOneTile(attackingDirection));
                    return enemyMoveDuration;
                }
                
            case SkeletonState.Attacking:
                base.Attack(attackingDirection, basicAttack);
                state = SkeletonState.Wait;
                return enemyAttackDuration;
            default:
                return 0;
        }
    }

    public override void TakeDamage(int damage)
    {
        base.TakeDamage(damage);
        
        isCounterAttackLoaded = true; // Prepara una flag para que al ejecutar su turno prepare un ataque directamente
    }
}
