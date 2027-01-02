using System.Collections.Generic;
using UnityEngine;

// Enemigo cuyos ataques son casillas calculadas en el código. Lo preparado en un turno cae en el siguiente
public abstract class PatternEnemy : Enemy
{
    [SerializeField] protected float attackDuration = 0.3f;
    [SerializeField] protected float moveDuration = 0.2f;
    [SerializeField] private GameObject attackHitbox;
    [Tooltip("Los jefes esconden las escaleras hasta que mueren.")]
    [SerializeField] private bool isBoss;

    private readonly List<(Vector2Int cell, int damage)> prepared = new List<(Vector2Int, int)>();
    private GameObject stairs;
    private int startingHealth;
    private int restingTurns;
    private SpriteRenderer body;
    private Color awakeColor;

    protected bool HasPrepared => prepared.Count > 0;
    protected bool IsBelowHalfHealth => actualHealth * 2 <= startingHealth;

    protected virtual void Awake()
    {
        enemyActionDuration = attackDuration;
        NosDespertamos();
        startingHealth = actualHealth;
        body = GetComponent<SpriteRenderer>();
        awakeColor = body.color;

        Stairs found = isBoss ? FindAnyObjectByType<Stairs>() : null;
        if (found != null)
        {
            stairs = found.gameObject;
            stairs.SetActive(false);
        }
    }

    public override void TakeDamage(int damage)
    {
        if (damage >= actualHealth && stairs != null) { stairs.SetActive(true); }
        base.TakeDamage(damage);
    }

    // Turnos sin hacer nada, oscurecido para que se vea que es el momento de pegarle
    protected void Rest(int turns)
    {
        restingTurns = turns;
        if (turns > 0) { body.color = new Color(awakeColor.r * 0.45f, awakeColor.g * 0.45f, awakeColor.b * 0.45f, awakeColor.a); }
    }

    // Gasta un turno de descanso, si le queda alguno
    protected bool SpendRestTurn()
    {
        if (restingTurns > 0)
        {
            restingTurns--;
            return true;
        }

        body.color = awakeColor;
        return false;
    }

    // Casilla inferior izquierda
    protected Vector2Int Anchor
    {
        get { return enemiesManager.GetCell(transform.position - new Vector3(Size - 1, Size - 1, 0) * 0.5f); }
    }

    protected Vector2Int PlayerCell => enemiesManager.GetCell(enemiesManager.PlayerReference.transform.position);

    protected static Vector3 CellCenter(Vector2Int cell) => new Vector3(cell.x + 0.5f, cell.y + 0.5f, 0);

    // Pasos en cuadrado desde el cuerpo hasta el jugador. 1 = pegado
    protected int DistanceToPlayer()
    {
        Vector2Int delta = PlayerCell - Anchor;
        int x = Mathf.Max(-delta.x, delta.x - (Size - 1), 0);
        int y = Mathf.Max(-delta.y, delta.y - (Size - 1), 0);
        return Mathf.Max(x, y);
    }

    // Enseña las casillas. El golpe llega al llamar a Strike
    protected void Prepare(IEnumerable<Vector2Int> cells, int damage)
    {
        HashSet<Vector2Int> room = RoomCells();
        foreach (Vector2Int cell in cells)
        {
            if (!room.Contains(cell)) { continue; }    // Ni muros ni fuera de la sala

            prepared.Add((cell, damage));
            Vector3 center = CellCenter(cell);
            enemiesManager.RegisterEnemyAttackTile(new BaseDamageAbility.TileAffected
            {
                coordX = center.x,
                coordY = center.y,
                damagePoint = damage
            });
        }
    }

    // El suelo que rodea al jugador
    protected HashSet<Vector2Int> RoomCells()
    {
        return AttackPatterns.Reachable(PlayerCell, 16, enemiesManager.IsWallCell);
    }

    // Golpea lo preparado. También rompe las rocas que haya en esas casillas
    protected void Strike()
    {
        foreach (var (cell, damage) in prepared) { HitCell(cell, damage); }
        prepared.Clear();
    }

    protected void CancelPrepared() => prepared.Clear();

    protected void HitCell(Vector2Int cell, int damage)
    {
        if (!HasAttacked) { AudioManager.Instance.PlaySound("enemy_attack"); }
        HasAttacked = true;

        Transform parent = new GameObject("EnemyStrike").transform;
        GameObject hit = Instantiate(attackHitbox, CellCenter(cell), Quaternion.identity, parent);
        EnemyAttackHitbox hitbox = hit.GetComponent<EnemyAttackHitbox>();
        hitbox.LifeDuration = attackDuration;
        hitbox.Damage = damage;

        if (enemiesManager.GetEnemyAt(cell, this) is RockObstacle rock) { rock.TakeDamage(damage); }
    }
}
