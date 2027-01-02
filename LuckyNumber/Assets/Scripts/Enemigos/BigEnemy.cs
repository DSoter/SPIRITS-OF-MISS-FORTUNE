using UnityEngine;
using System.Collections.Generic;


public class BigEnemy : Enemy
{
    [SerializeField] float enemyAttackDuration;
    [SerializeField] float enemyMoveDuration;
    [SerializeField] EnemyAttack innerAttack;
    [SerializeField] EnemyAttack outerAttack;
    [SerializeField] EnemyAttack outerOuterAttack;
    [SerializeField] EnemyAttack smashAttack;
    [SerializeField] int maxBerserkTurns;
    [SerializeField] GameObject stairs;
    private int berserkTurns;
    private Vector3 attackingDirection;
    public override int Size => 2;

    public enum BossState
    {
        Wait, Ready, AreaAttacking, Attacking2ElRetorno, Attacking3AhoraEsPersonal, BerserkPrepare, BerserkAttack, SmashAttacking
    }
    public override IEnumerable<GlossaryAttack> GlossaryAttacks()
    {
        yield return GlossaryAttack.FromTiles("Smash", smashAttack.TileAffecteds, Size);
        yield return GlossaryAttack.FromTiles("Wave 1", innerAttack.TileAffecteds, Size);
        yield return GlossaryAttack.FromTiles("Wave 2", outerAttack.TileAffecteds, Size);
        yield return GlossaryAttack.FromTiles("Wave 3", outerOuterAttack.TileAffecteds, Size);
    }

    private void Awake()
    {
        base.enemyActionDuration = enemyAttackDuration;
        base.NosDespertamos();
        // En la sala de pruebas no hay escaleras
        Stairs found = FindAnyObjectByType<Stairs>();
        stairs = found != null ? found.gameObject : null;
        if (stairs != null) { stairs.SetActive(false); }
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
                attackingDirection = IsAtAttackRange() ? DirectionToPlayer() : StepTowardsPlayer();
                if (IsCloseRange())
                {
                    base.PrepareAttack(attackingDirection, smashAttack.TileAffecteds);
                    state = BossState.SmashAttacking;
                    return enemyAttackDuration;
                }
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
            case BossState.SmashAttacking:
                base.Attack(attackingDirection, smashAttack);
                state = BossState.Wait;
                return enemyAttackDuration;
            case BossState.AreaAttacking:
                base.Attack(attackingDirection, innerAttack);
                
                base.PrepareAttack(attackingDirection, outerAttack.TileAffecteds);
                if (berserkTurns > 0)
                {
                    state = BossState.BerserkPrepare;
                }
                else
                {
                    state = BossState.Attacking2ElRetorno;
                }
                return enemyAttackDuration;
            case BossState.Attacking2ElRetorno:
                base.Attack(attackingDirection, outerAttack);
                state = BossState.Attacking3AhoraEsPersonal;
                base.PrepareAttack(attackingDirection, outerOuterAttack.TileAffecteds);
                return enemyAttackDuration;
            case BossState.BerserkPrepare:
                base.Attack(attackingDirection, outerAttack);
                state = BossState.BerserkAttack;
                base.PrepareAttack(attackingDirection, outerOuterAttack.TileAffecteds);
                base.PrepareAttack(attackingDirection, innerAttack.TileAffecteds);
                return enemyAttackDuration;
            case BossState.BerserkAttack:
                base.Attack(attackingDirection, outerOuterAttack);
                base.Attack(attackingDirection, innerAttack);
                berserkTurns--;
                if(berserkTurns == 0)
                {
                    state = BossState.Wait;
                }
                else
                {
                    state = BossState.BerserkPrepare;
                    base.PrepareAttack(attackingDirection, outerAttack.TileAffecteds);
                }
                return enemyAttackDuration;
            case BossState.Attacking3AhoraEsPersonal:
                base.Attack(attackingDirection, outerOuterAttack);
                state = BossState.Ready;
                return enemyAttackDuration;
            default:
                return 0;
        }
    }

    private bool IsAtAttackRange()
    {
        Vector3 playerPosition = enemiesManager.PlayerReference.transform.position;
        if (Mathf.Abs(playerPosition.x - transform.position.x) <= 4 && Mathf.Abs(playerPosition.y - transform.position.y) <= 4)
        {
            return true;
        }
        return false;
    }
    private bool IsCloseRange()
    {
        Vector3 playerPosition = enemiesManager.PlayerReference.transform.position;
        if (Mathf.Abs(playerPosition.x - transform.position.x) <= 2 && Mathf.Abs(playerPosition.y - transform.position.y) <= 2)
        {
            if(Mathf.Abs(playerPosition.x - transform.position.x) == 1.5 && Mathf.Abs(playerPosition.y - transform.position.y) == 1.5)
            {
                return false;
            }
            return true;
        }
        return false;
    }
    public override void TakeDamage(int damage)
    {
        if(damage >= actualHealth)
        {
            if(stairs != null) { stairs.SetActive(true); }
        }
        base.TakeDamage(damage);
        if (actualHealth < 15)
        {
            berserkTurns = maxBerserkTurns;
        }
    }
    //public bool
}


