using System;
using System.Collections.Generic;
using UnityEngine;

// Copia más difícil del jefe grande. Encadena golpes y lanza rocas a la casilla del jugador.
// Con media vida deja de descansar entre ataques, alarga las cadenas y lanza tres rocas
public class RockBoss : PatternEnemy
{
    [SerializeField] private RockObstacle rockPrefab;
    [SerializeField, Min(1)] private int maxRocks = 6;
    [Tooltip("Cada cuántos ataques lanza rocas.")]
    [SerializeField, Min(1)] private int attacksPerRockThrow = 3;
    [SerializeField, Min(0)] private int heavyDamage = 2;
    [SerializeField, Min(0)] private int lightDamage = 1;

    public override int Size => 2;

    private readonly Queue<Action> followUps = new Queue<Action>();
    private readonly List<Vector2Int> rockTargets = new List<Vector2Int>();
    private readonly List<RockObstacle> rocks = new List<RockObstacle>();
    private int attacksSinceRock;

    public override IEnumerable<GlossaryAttack> GlossaryAttacks()
    {
        yield return new GlossaryAttack("Stomp 1", AttackPatterns.Ring(Vector2Int.zero, Size, 1), heavyDamage);
        yield return new GlossaryAttack("Stomp 2", AttackPatterns.Ring(Vector2Int.zero, Size, 2), lightDamage);
        yield return new GlossaryAttack("Stomp 3 (enraged)", AttackPatterns.Ring(Vector2Int.zero, Size, 3), lightDamage);
        yield return new GlossaryAttack("Slam", AttackPatterns.Slam(Vector2Int.zero, Size, Vector2Int.up, 5), heavyDamage);
        yield return new GlossaryAttack("Rock", new[] { Vector2Int.zero }, heavyDamage, true);
        // Con media vida caen dos más, en dos diagonales al azar
        yield return new GlossaryAttack("Rocks (enraged)", new[] { Vector2Int.zero, new Vector2Int(-1, 1), new Vector2Int(1, -1) }, heavyDamage, true);
    }

    public override float TakeTurn()
    {
        if (IsDead || IsVeryFar()) { return 0; }

        bool struck = HasPrepared;
        if (struck)
        {
            Strike();
            DropRocks();
        }

        if (followUps.Count > 0)
        {
            followUps.Dequeue()();
            return attackDuration;
        }

        // Sin enfadarse, el turno del último golpe es el hueco para pegarle
        if (struck && !IsBelowHalfHealth) { return attackDuration; }

        return ChooseAttack();
    }

    private float ChooseAttack()
    {
        int distance = DistanceToPlayer();
        bool enraged = IsBelowHalfHealth;

        if (attacksSinceRock >= attacksPerRockThrow - 1 || (distance > 5 && attacksSinceRock > 0))
        {
            ThrowRocks();
        }
        else if (distance <= 2)
        {
            attacksSinceRock++;
            Stomp(1, heavyDamage);
            followUps.Enqueue(() => Stomp(2, lightDamage));
            if (enraged) { followUps.Enqueue(() => Stomp(3, lightDamage)); }
        }
        else if (distance <= 5)
        {
            attacksSinceRock++;
            Slam();
            followUps.Enqueue(enraged ? (Action)Slam : () => Stomp(1, lightDamage));
            if (enraged) { followUps.Enqueue(ThrowRocks); }
        }
        else
        {
            attacksSinceRock++;
            StartCoroutine(MoveOneTile(StepTowardsPlayer()));
            return moveDuration;
        }

        return attackDuration;
    }

    private void Stomp(int ring, int damage) => Prepare(AttackPatterns.Ring(Anchor, Size, ring), damage);

    private void Slam()
    {
        Vector3 direction = DirectionToPlayer();
        Prepare(AttackPatterns.Slam(Anchor, Size, new Vector2Int((int)direction.x, (int)direction.y), 5), heavyDamage);
    }

    // Una a la casilla del jugador. Enfadado, dos más en diagonal, así siempre hay salida en línea recta
    private void ThrowRocks()
    {
        attacksSinceRock = 0;
        rockTargets.Add(PlayerCell);

        if (IsBelowHalfHealth)
        {
            List<Vector2Int> corners = new List<Vector2Int>
            {
                new Vector2Int(1, 1), new Vector2Int(-1, 1), new Vector2Int(1, -1), new Vector2Int(-1, -1)
            };
            for (int i = 0; i < 2; i++)
            {
                int index = UnityEngine.Random.Range(0, corners.Count);
                rockTargets.Add(PlayerCell + corners[index]);
                corners.RemoveAt(index);
            }
        }

        HashSet<Vector2Int> room = RoomCells();
        rockTargets.RemoveAll(cell => !room.Contains(cell));
        Prepare(rockTargets, heavyDamage);
    }

    // La roca se queda si no cae encima de nadie
    private void DropRocks()
    {
        foreach (Vector2Int cell in rockTargets)
        {
            if (cell == PlayerCell || enemiesManager.GetEnemyAt(cell) != null) { continue; }

            RockObstacle rock = Instantiate(rockPrefab, CellCenter(cell), Quaternion.identity);
            enemiesManager.AddEnemy(rock);
            rocks.Add(rock);
        }
        rockTargets.Clear();

        rocks.RemoveAll(rock => rock == null || rock.IsDead);
        while (rocks.Count > maxRocks)
        {
            rocks[0].Crumble();
            rocks.RemoveAt(0);
        }
    }

    // Sus rocas se deshacen con él
    public override void TakeDamage(int damage)
    {
        base.TakeDamage(damage);
        if (!IsDead) { return; }

        foreach (RockObstacle rock in rocks)
        {
            if (rock != null && !rock.IsDead) { rock.Crumble(); }
        }
        rocks.Clear();
    }
}
