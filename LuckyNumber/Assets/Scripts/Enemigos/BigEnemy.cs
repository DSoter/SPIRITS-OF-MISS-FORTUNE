using UnityEngine;


public class BigEnemy : Enemy
{
    [SerializeField] float enemyAttackDuration;
    [SerializeField] float enemyMoveDuration;
    [SerializeField] EnemyAttack innerAttack;
    [SerializeField] EnemyAttack outerAttack;
    [SerializeField] EnemyAttack outerOuterAttack;
    private Vector3 attackingDirection;

    public enum BossState
    {
        Wait, Ready, AreaAttacking, Attacking2ElRetorno, Attacking3AhoraEsPersonal
    }
    private void Awake()
    {
        base.enemyActionDuration = enemyAttackDuration;
        base.NosDespertamos();
    }
    public BossState state = BossState.Wait;
    public override float TakeTurn()
    {
        if (IsVeryFar()) { return 0; }
        switch (state)
        {
            case BossState.Wait:
                state = BossState.Ready;

                return 0;
            case BossState.Ready:
                attackingDirection = TurnToPlayer();
                if (IsAtAttackRange())
                {
                    base.PrepareAttack(attackingDirection, innerAttack.TileAffecteds);
                    state = BossState.AreaAttacking;
                    return enemyAttackDuration;
                }
                else
                {
                    state = BossState.Wait;
                    StartCoroutine(MoveOneTile(attackingDirection));
                    return enemyMoveDuration;
                }

            case BossState.AreaAttacking:
                base.Attack(attackingDirection, innerAttack);
                state = BossState.Attacking2ElRetorno;
                base.PrepareAttack(attackingDirection, outerAttack.TileAffecteds);
                return enemyAttackDuration;
            case BossState.Attacking2ElRetorno:
                base.Attack(attackingDirection, outerAttack);
                state = BossState.Wait;
                return enemyAttackDuration;
            default:
                return 0;
        }
    }

    private bool IsAtAttackRange()
    {
        Vector3 playerPosition = enemiesManager.PlayerReference.transform.position;
        if (Mathf.Abs(playerPosition.x - transform.position.x) <= 3 && Mathf.Abs(playerPosition.y - transform.position.y) <= 3)
        {
            return true;
        }
        return false;
    }
    //public bool
}


