using System.Collections.Generic;
using UnityEngine;

// Embestidor: en línea recta con el jugador marca el pasillo y al turno siguiente se lanza por él.
// Después descansa. Si se ha estrellado contra un muro o una roca, descansa más
public class Charger : PatternEnemy
{
    [SerializeField, Min(1)] private int chargeLength = 8;
    [SerializeField, Min(1)] private int sightRange = 6;
    [SerializeField, Min(0)] private int chargeDamage = 1;
    [Tooltip("Turnos sin actuar después de una embestida.")]
    [SerializeField, Min(0)] private int recoverTurns = 2;
    [Tooltip("Turnos sin actuar si la embestida acaba contra algo.")]
    [SerializeField, Min(0)] private int stunTurns = 3;

    private Vector2Int chargeDirection;

    public override IEnumerable<GlossaryAttack> GlossaryAttacks()
    {
        yield return new GlossaryAttack("Charge", AttackPatterns.Slam(Vector2Int.zero, Size, Vector2Int.up, chargeLength), chargeDamage);
    }

    public override float TakeTurn()
    {
        if (IsDead || IsVeryFar()) { return 0; }

        if (SpendRestTurn()) { return 0; }

        if (HasPrepared) { return Charge(); }

        if (TryAim(out chargeDirection))
        {
            Prepare(ChargePath(), chargeDamage);
            return attackDuration;
        }

        StartCoroutine(MoveOneTile(StepTowardsPlayer()));
        return moveDuration;
    }

    private bool TryAim(out Vector2Int direction)
    {
        direction = Vector2Int.zero;
        Vector2Int delta = PlayerCell - Anchor;
        if (delta.x != 0 && delta.y != 0) { return false; }

        int distance = Mathf.Abs(delta.x + delta.y);
        if (distance == 0 || distance > sightRange) { return false; }

        direction = new Vector2Int(System.Math.Sign(delta.x), System.Math.Sign(delta.y));
        for (int i = 1; i < distance; i++)
        {
            if (IsSolid(Anchor + direction * i)) { return false; }
        }
        return true;
    }

    // Hasta el primer obstáculo. El jugador no la corta, porque puede apartarse
    private List<Vector2Int> ChargePath()
    {
        List<Vector2Int> path = new List<Vector2Int>();
        for (int i = 1; i <= chargeLength; i++)
        {
            Vector2Int cell = Anchor + chargeDirection * i;
            if (IsSolid(cell)) { break; }
            path.Add(cell);
        }
        return path;
    }

    // El camino se vuelve a mirar: puede haber cambiado desde que se marcó
    private float Charge()
    {
        CancelPrepared();
        Vector2Int end = Anchor;
        bool crashed = false;

        for (int i = 1; i <= chargeLength; i++)
        {
            Vector2Int cell = Anchor + chargeDirection * i;
            if (IsSolid(cell))
            {
                crashed = true;
                if (enemiesManager.GetEnemyAt(cell, this) is RockObstacle) { HitCell(cell, chargeDamage); }
                break;
            }

            HitCell(cell, chargeDamage);
            if (cell == PlayerCell) { break; }    // Se para delante de él
            end = cell;
        }

        Rest(crashed ? stunTurns : recoverTurns);
        StartCoroutine(MoveTo(CellCenter(end)));
        return attackDuration;
    }

    private bool IsSolid(Vector2Int cell)
    {
        return enemiesManager.IsWallCell(cell) || enemiesManager.GetEnemyAt(cell, this) != null;
    }
}
