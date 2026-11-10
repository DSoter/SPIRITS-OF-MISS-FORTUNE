using UnityEngine;

public class SunChaman : Enemy
{
    [SerializeField] float enemyAttackDuration;
    [SerializeField] float enemyMoveDuration;
    [SerializeField] EnemyAttack beamAttack;
    [SerializeField] EnemyAttack slashAttack;
    [SerializeField] int beamRange;
    private Vector3 attackingDirection;

    private bool isCounterAttackLoaded = false;
    public enum ChamanState
    {
        Wait, Ready, Attacking, CounterAttacking
    }
    public ChamanState state = ChamanState.Wait;
    public override float TakeTurn()
    {
        switch (state)
        {
            case ChamanState.Wait:

                // Si el enemigo habia recibido daño del jugador, puede comenzar a preparar un ataque directamente
                if (isCounterAttackLoaded)
                {
                    if (base.IsNextToPlayer())
                    {
                        isCounterAttackLoaded = false;
                        attackingDirection = TurnToPlayer();
                        base.PrepareAttack(attackingDirection, slashAttack.TileAffecteds);
                        state = ChamanState.CounterAttacking;
                        return enemyAttackDuration;
                    }
                }

                state = ChamanState.Ready;

                return 0;
            case ChamanState.Ready:
                attackingDirection = TurnToPlayer();
                if (HasPlayerAtRange(beamRange))
                {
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

    private bool HasPlayerAtRange(int attackRange)
    {
        Vector3 playerPosition = enemiesManager.PlayerReference.transform.position;

        float x = playerPosition.x - transform.position.x;
        float y = playerPosition.y - transform.position.y;
        return ((x == 0 && Mathf.Abs(y) <= attackRange) || (y == 0 && Mathf.Abs(x) <= attackRange));
    }

    public override void TakeDamage(int damage)
    {
        base.TakeDamage(damage);
        Debug.Log("Has pegado al chaman");
        isCounterAttackLoaded = true; // Prepara una flag para que al ejecutar su turno prepare un ataque directamente
    }
}
