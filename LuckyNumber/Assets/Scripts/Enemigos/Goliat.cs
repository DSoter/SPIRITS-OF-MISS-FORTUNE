using UnityEngine;
using System.Collections.Generic;

public class Goliat: Enemy
{
    [SerializeField] float enemyAttackDuration;
    [SerializeField] float enemyMoveDuration;
    [SerializeField] EnemyAttack innerAttack;
    [SerializeField] EnemyAttack outerAttack;
    private Vector3 attackingDirection;

    public enum GoliatState
    {
        Wait, Ready, Attacking, Attacking2ElRetorno
    }
    public override IEnumerable<GlossaryAttack> GlossaryAttacks()
    {
        yield return GlossaryAttack.FromTiles("Inner ring", innerAttack.TileAffecteds);
        yield return GlossaryAttack.FromTiles("Outer ring", outerAttack.TileAffecteds);
    }

    private void Awake()
    {
        base.enemyActionDuration = enemyAttackDuration;
        base.NosDespertamos();
    }
    public GoliatState state = GoliatState.Wait;
    public override float TakeTurn()
    {
        if (IsVeryFar()) { return 0; }
        switch (state)
        {
            case GoliatState.Wait:
                state = GoliatState.Ready;

                return 0;
            case GoliatState.Ready:
                attackingDirection = IsAtAttackRange() ? DirectionToPlayer() : StepTowardsPlayer();
                if (IsAtAttackRange())
                {
                    base.PrepareAttack(attackingDirection, innerAttack.TileAffecteds);
                    state = GoliatState.Attacking;
                    return enemyAttackDuration;
                }
                else
                {
                    state = GoliatState.Wait;
                    StartCoroutine(MoveOneTile(attackingDirection));
                    return enemyMoveDuration;
                }

            case GoliatState.Attacking:
                base.Attack(attackingDirection, innerAttack);
                state = GoliatState.Attacking2ElRetorno;
                base.PrepareAttack(attackingDirection, outerAttack.TileAffecteds);
                return enemyAttackDuration;
            case GoliatState.Attacking2ElRetorno:
                base.Attack(attackingDirection, outerAttack);
                state = GoliatState.Wait;
                return enemyAttackDuration;
            default:
                return 0;
        }
    }

    private bool IsAtAttackRange()
    {
        Vector3 playerPosition = enemiesManager.PlayerReference.transform.position;
        if (Mathf.Abs(playerPosition.x - transform.position.x) <= 2 && Mathf.Abs(playerPosition.y - transform.position.y) <= 2)
        {
            return true;
        }
        return false;
    }
    //public bool
}

