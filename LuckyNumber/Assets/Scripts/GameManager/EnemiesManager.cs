using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.Tilemaps;

public class EnemiesManager : MonoBehaviour
{
    [SerializeField] MovingPlayer playerReference;

    [SerializeField] GameObject testingEnemy;

    private List<Enemy> enemiesReferences = new List<Enemy>();
    public List<Enemy> EnemiesReferences {  get { return enemiesReferences; } set { enemiesReferences = value; } }
    [SerializeField] Transform[] enemySpawners;

    public MovingPlayer PlayerReference {  get { return playerReference; } set { playerReference = value; } }
    private PreviewManager previewManager;

    // Events
    public event Action OnEnemyDeath;
    public event Action OnEnemiesTurnStarted;

    private void Awake()
    {
        playerReference = FindAnyObjectByType<MovingPlayer>();
        previewManager = FindAnyObjectByType<PreviewManager>();
    }
    [Tooltip("Ancho y alto en casillas, centrado en el jugador. Fuera de él los enemigos están inactivos. Usa números impares.")]
    [SerializeField] private Vector2Int mapSize = new Vector2Int(21, 15);
    private Tilemap[] wallTilemaps = new Tilemap[0];
    private DistanceMap distanceMap;

    [Tooltip("Pasos de más que puede tener un rodeo para esquivar a otros enemigos. Si es más largo, esperan detrás.")]
    [SerializeField, Min(0)] private int maxDetour = 2;
    private readonly HashSet<Vector2Int> occupiedCells = new HashSet<Vector2Int>();
    private readonly Dictionary<Vector2Int, bool> wallCache = new Dictionary<Vector2Int, bool>(); // Se vacía cada turno
    private readonly HashSet<Vector2Int> pickupCells = new HashSet<Vector2Int>();

    [Tooltip("Si está activado, todos preparan y lanzan sus ataques a la vez. Si no, uno detrás de otro.")]
    [SerializeField] private bool simultaneousAttacks = true;

    [Tooltip("Si está activado, todos se mueven a la vez. Si no, uno detrás de otro.")]
    [SerializeField] private bool simultaneousMovement = true;

    public IEnumerator DoEnemiesActions()
    {
        if (playerReference == null) { playerReference = FindAnyObjectByType<MovingPlayer>(); }
        enemiesReferences.RemoveAll(e => e == null); // Quita los enemigos muertos
        OnEnemiesTurnStarted?.Invoke();     // Puede cerrar una sala, así que va antes de buscar los caminos
        UpdateDistanceMap();

        // Primero los más cercanos, para que no estorben a los de detrás
        List<Enemy> turnOrder = enemiesReferences
            .Where(e => e != null && e.IsAwake)
            .OrderBy(e => distanceMap.GetDistance(AnchorCell(e.transform.position, e.Size), e.Size, e.CanPassWalls))
            .ToList();

        // Fase 1: todos deciden. Los ataques se lanzan ya y los movimientos quedan reservados
        float attackEnd = Time.time;    // Fin del último golpe
        float prepareEnd = Time.time;   // Fin de la última preparación (no tiene animación)
        List<(Enemy enemy, float duration)> movers = new List<(Enemy, float)>();

        foreach (Enemy enemy in turnOrder)
        {
            if (GameManager.Instance.IsInTransition) { yield break; }   // The rest of the turn is lost with the level
            if (enemy == null) { continue; }

            enemy.HasAttacked = false;
            enemy.MovementReleased = false;
            float timeOnAction = enemy.TakeTurn();

            if (enemy.IsMoving)
            {
                movers.Add((enemy, timeOnAction));
            }
            else if (!simultaneousAttacks)
            {
                if (timeOnAction > 0) { yield return new WaitForSeconds(timeOnAction); }
            }
            else if (enemy.HasAttacked)
            {
                attackEnd = Mathf.Max(attackEnd, Time.time + timeOnAction);
            }
            else
            {
                prepareEnd = Mathf.Max(prepareEnd, Time.time + timeOnAction);
            }
        }

        if (attackEnd > Time.time) { yield return new WaitForSeconds(attackEnd - Time.time); }
        if (GameManager.Instance.IsInTransition) { yield break; }   // An attack may have started the transition

        // Fase 2: movimientos
        if (simultaneousMovement)
        {
            float endTime = prepareEnd;
            foreach (var (enemy, duration) in movers)
            {
                if (enemy == null) { continue; }
                enemy.MovementReleased = true;
                endTime = Mathf.Max(endTime, Time.time + duration);
            }
            if (endTime > Time.time) { yield return new WaitForSeconds(endTime - Time.time); }
            while (movers.Any(m => m.enemy != null && m.enemy.IsMoving)) { yield return null; }
        }
        else
        {
            if (prepareEnd > Time.time) { yield return new WaitForSeconds(prepareEnd - Time.time); }

            // En el mismo orden en que han decidido, para no pisar a uno que aún no ha salido
            foreach (var (enemy, duration) in movers)
            {
                if (GameManager.Instance.IsInTransition) { yield break; }
                if (enemy == null) { continue; }
                enemy.MovementReleased = true;
                yield return new WaitForSeconds(duration);
                while (enemy != null && enemy.IsMoving) { yield return null; }
            }
        }

        // Para que los raycasts del jugador vean ya las nuevas posiciones
        Physics2D.SyncTransforms();
    }

    private void UpdateDistanceMap()
    {
        // Se buscan cada turno porque cambian entre escenas y se pueden activar muros
        wallTilemaps = FindObjectsByType<Tilemap>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .Where(t => t.CompareTag("Wall"))
            .ToArray();

        wallCache.Clear();

        // Cofres, altares y tiendas: ningún enemigo puede pisarlos
        pickupCells.Clear();
        foreach (GameObject pickup in GameObject.FindGameObjectsWithTag("Pickup"))
        {
            pickupCells.Add(WorldToCell(pickup.transform.position));
        }

        // Se crea cada turno para que los cambios en el Inspector se apliquen también en Play
        distanceMap = new DistanceMap(mapSize.x / 2, mapSize.y / 2, IsWall, pickupCells.Contains);
        distanceMap.Recalculate(WorldToCell(playerReference.transform.position));
    }

    public bool IsInsideMap(Enemy enemy)
    {
        return distanceMap.Contains(AnchorCell(enemy.transform.position, enemy.Size), enemy.Size);
    }

    public Vector3 GetStepDirection(Enemy enemy)
    {
        Vector2Int from = AnchorCell(enemy.transform.position, enemy.Size);
        FillOccupiedCells(enemy);
        if (!distanceMap.TryGetNextStep(from, enemy.Size, enemy.CanPassWalls, maxDetour,
                                        anchor => IsOccupied(anchor, enemy.Size), out Vector2Int next))
        {
            return Vector3.zero;
        }

        Vector2Int step = next - from;
        return new Vector3(step.x, step.y, 0);
    }

    // Casilla inferior izquierda. Un enemigo de 2x2 tiene su posición en el centro de sus 4 casillas
    private Vector2Int AnchorCell(Vector3 position, int size)
    {
        float offset = (size - 1) * 0.5f;
        return WorldToCell(position - new Vector3(offset, offset, 0));
    }

    private Vector2Int WorldToCell(Vector3 position)
    {
        if (wallTilemaps.Length == 0) { return Vector2Int.FloorToInt(position); }
        return (Vector2Int)wallTilemaps[0].WorldToCell(position);
    }

    private Vector3 CellCenter(Vector2Int cell)
    {
        if (wallTilemaps.Length == 0) { return new Vector3(cell.x + 0.5f, cell.y + 0.5f, 0); }
        return wallTilemaps[0].GetCellCenterWorld((Vector3Int)cell);
    }

    private bool IsWall(Vector2Int cell)
    {
        if (!wallCache.TryGetValue(cell, out bool wall))
        {
            wall = HasWallTile(cell);
            wallCache.Add(cell, wall);
        }
        return wall;
    }

    private bool HasWallTile(Vector2Int cell)
    {
        Vector3 center = CellCenter(cell);
        foreach (Tilemap t in wallTilemaps)
        {
            if (t.gameObject.activeInHierarchy && t.HasTile(t.WorldToCell(center))) { return true; }
        }
        return false;
    }

    // Casillas de todos los demás enemigos (su destino, si ya han decidido moverse)
    private void FillOccupiedCells(Enemy self)
    {
        occupiedCells.Clear();

        foreach (Enemy other in enemiesReferences)
        {
            if (other == null || other == self) { continue; }

            Vector2Int anchor = AnchorCell(other.LogicalPosition, other.Size);
            for (int x = 0; x < other.Size; x++)
            {
                for (int y = 0; y < other.Size; y++)
                {
                    occupiedCells.Add(anchor + new Vector2Int(x, y));
                }
            }
        }
    }

    private bool IsOccupied(Vector2Int anchor, int size)
    {
        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                if (occupiedCells.Contains(anchor + new Vector2Int(x, y))) { return true; }
            }
        }
        return false;
    }

    // Para los enemigos que eligen sus casillas. Los muros son los del turno actual
    public Vector2Int GetCell(Vector3 position) => WorldToCell(position);
    public bool IsWallCell(Vector2Int cell) => IsWall(cell);
    public bool IsPickupCell(Vector2Int cell) => pickupCells.Contains(cell);

    public Enemy GetEnemyAt(Vector2Int cell, Enemy except = null)
    {
        foreach (Enemy enemy in enemiesReferences)
        {
            if (enemy == null || enemy == except || enemy.IsDead) { continue; }

            Vector2Int anchor = AnchorCell(enemy.LogicalPosition, enemy.Size);
            if (new RectInt(anchor, Vector2Int.one * enemy.Size).Contains(cell)) { return enemy; }
        }
        return null;
    }

    public void AddEnemy(Enemy enemy)
    {
        enemy.enemiesManager = this;
        enemiesReferences.Add(enemy);
    }

    public void RegisterEnemyAttackTile(BaseDamageAbility.TileAffected tile)
    {
        previewManager.RegisterTile(tile, PreviewManager.TypeTile.EnemyAttack);
    }

    public void CountEnemyDeath()
    {
        OnEnemyDeath?.Invoke();
    }
}
