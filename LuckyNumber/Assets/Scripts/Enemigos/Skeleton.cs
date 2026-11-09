using UnityEngine;

public class Skeleton : Enemy
{
    [SerializeField] float enemyAttackDuration;
    [SerializeField] float enemyMoveDuration;
    [SerializeField] EnemyAttack basicAttack;
    private Vector3 attackingDirection;
    public enum SkeletonState
    {
        Wait, Ready, Attacking
    }
    public SkeletonState state = SkeletonState.Wait;
    public override float TakeTurn()
    {
        switch (state)
        {
            case SkeletonState.Wait:
                state = SkeletonState.Ready;

                return 0;
            case SkeletonState.Ready:
                attackingDirection = TurnToPlayer();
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
}
