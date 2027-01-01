using UnityEngine;

// El Crupier: alterna una ruleta en tablero de ajedrez, que obliga a moverse cada turno,
// con una serie de aspas y rombos sobre el jugador. Después se teletransporta cerca
public class Croupier : PatternEnemy
{
    [SerializeField, Min(1)] private int rouletteRadius = 3;
    [SerializeField, Min(1)] private int rouletteSpins = 3;
    [SerializeField, Min(1)] private int diagonalLength = 4;
    [SerializeField, Min(0)] private int damage = 1;
    [SerializeField, Min(1)] private int teleportDistance = 3;

    private enum Phase { Roulette, Cards, Teleport }

    private Phase phase = Phase.Roulette;
    private int step;
    private Vector2Int rouletteCenter;

    public override float TakeTurn()
    {
        if (IsDead || IsVeryFar()) { return 0; }

        bool struck = HasPrepared;
        if (struck) { Strike(); }

        switch (phase)
        {
            case Phase.Roulette:
                if (step == 0) { rouletteCenter = PlayerCell; }
                int radius = IsBelowHalfHealth ? rouletteRadius + 1 : rouletteRadius;
                // Siempre del color que pisa el jugador: tiene que dar un paso
                Prepare(AttackPatterns.Checker(rouletteCenter, radius, PlayerCell), damage);
                Advance(rouletteSpins, Phase.Cards);
                return attackDuration;

            case Phase.Cards:
                // Con media vida no hay descanso entre fases
                if (step == 0 && struck && !IsBelowHalfHealth)
                {
                    step = 1;
                    return attackDuration;
                }
                int card = IsBelowHalfHealth && step == 0 ? 1 : step;
                Prepare(card == 2 ? AttackPatterns.Diamond(PlayerCell) : AttackPatterns.Diagonals(PlayerCell, diagonalLength), damage);
                step = card;
                Advance(4, Phase.Teleport);
                return attackDuration;

            default:
                if (struck && !IsBelowHalfHealth) { return attackDuration; }
                phase = Phase.Roulette;
                return Teleport();
        }
    }

    private void Advance(int steps, Phase next)
    {
        step++;
        if (step < steps) { return; }

        step = 0;
        phase = next;
    }

    // A una casilla libre a cierta distancia del jugador
    private float Teleport()
    {
        Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
        int first = Random.Range(0, directions.Length);

        for (int i = 0; i < directions.Length; i++)
        {
            Vector2Int cell = PlayerCell + directions[(first + i) % directions.Length] * teleportDistance;
            if (enemiesManager.IsWallCell(cell) || enemiesManager.GetEnemyAt(cell, this) != null) { continue; }

            StartCoroutine(MoveTo(CellCenter(cell)));
            return moveDuration;
        }
        return 0;
    }
}
