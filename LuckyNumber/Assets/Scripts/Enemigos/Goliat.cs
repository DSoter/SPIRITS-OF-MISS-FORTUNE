using UnityEngine;

public class Goliat: Enemy
{
    [SerializeField] float enemyAttackDuration;
    [SerializeField] float enemyMoveDuration;
    [SerializeField] EnemyAttack innerAttack;
    [SerializeField] EnemyAttack outerAttack;
    private Vector3 attackingDirection;

    public enum GoliatState
    {
        Wait, Ready, Attacking, Preparing2ElRetorno, Attacking2ElRetorno
    }
    private void Awake()
    {
        base.enemyActionDuration = enemyAttackDuration;
    }
    public GoliatState state = GoliatState.Wait;
    public override float TakeTurn()
    {
        switch (state)
        {
            case GoliatState.Wait:
                state = GoliatState.Ready;

                return 0;
            case GoliatState.Ready:
                attackingDirection = TurnToPlayer();
                if (base.IsNextToPlayer())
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
            case GoliatState.Preparing2ElRetorno:
                base.PrepareAttack(attackingDirection, outerAttack.TileAffecteds);
                state = GoliatState.Attacking2ElRetorno;
                return enemyAttackDuration;
            case GoliatState.Attacking2ElRetorno:
                base.Attack(attackingDirection, outerAttack);
                state = GoliatState.Wait;
                return enemyAttackDuration;
            default:
                return 0;
        }
    }

   //public bool
}

