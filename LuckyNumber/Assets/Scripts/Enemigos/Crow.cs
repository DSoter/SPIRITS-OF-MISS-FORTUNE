using UnityEngine;
using System.Collections.Generic;

public class Crow : Enemy
{
    [SerializeField] float enemyAttackDuration;
    [SerializeField] float enemyMoveDuration;
    [SerializeField] EnemyAttack basicAttack;
    private Vector3 attackingDirection;
    public override bool CanPassWalls => true;
    public override IEnumerable<GlossaryAttack> GlossaryAttacks()
    {
        yield return GlossaryAttack.FromTiles("Peck", basicAttack.TileAffecteds);
    }

    private void Awake()
    {
        base.enemyActionDuration = enemyAttackDuration;
        base.NosDespertamos();
    }
    public enum CrowState
    {
       Ready, Attacking
    }
    public CrowState state = CrowState.Ready;
    public override float TakeTurn()
    {
        if (IsVeryFar()) { return 0; }
        switch (state)
        {
            case CrowState.Ready:
                attackingDirection = IsNextToPlayer() ? DirectionToPlayer() : StepTowardsPlayer();
                if (base.IsNextToPlayer())
                {
                    base.PrepareAttack(attackingDirection, basicAttack.TileAffecteds);
                    state = CrowState.Attacking;
                    return enemyAttackDuration;
                }
                else
                {
                    state = CrowState.Ready;
                    StartCoroutine(MoveOneTile(attackingDirection));
                    return enemyMoveDuration;
                }

            case CrowState.Attacking:
                base.Attack(attackingDirection, basicAttack);
                state = CrowState.Ready;
                return enemyAttackDuration;
            default:
                return 0;
        }
    }
}
