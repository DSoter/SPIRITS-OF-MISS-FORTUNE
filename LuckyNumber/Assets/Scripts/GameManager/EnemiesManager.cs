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

    // Los enemigos no empiezan a moverse hasta que terminan los ataques
    public bool MovementAllowed { get; private set; } = true;

    [Tooltip("Si está activado, todos preparan y lanzan sus ataques a la vez. Si no, uno detrás de otro.")]
    [SerializeField] private bool simultaneousAttacks = true;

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
        MovementAllowed = false;
        float attackEnd = Time.time;    // Fin del último golpe
        float prepareEnd = Time.time;   // Fin de la última preparación (no tiene animación)
        float moveDuration = 0;

        foreach (Enemy enemy in turnOrder)
        {
            if (GameManager.Instance.IsInTransition) { yield break; }   // The rest of the turn is lost with the level
            if (enemy == null) { continue; }

            enemy.HasAttacked = false;
            float timeOnAction = enemy.TakeTurn();

            if (enemy.IsMoving)
            {
                moveDuration = Mathf.Max(moveDuration, timeOnAction);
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

        // Fase 2: todos los movimientos a la vez
        MovementAllowed = true;
        float endTime = Mathf.Max(prepareEnd, Time.time + moveDuration);
        if (endTime > Time.time) { yield return new WaitForSeconds(endTime - Time.time); }
        while (turnOrder.Any(e => e != null && e.IsMoving)) { yield return null; }

        // Para que los raycasts del jugador vean ya las nuevas posiciones
        Physics2D.SyncTransforms();
    }

    private void UpdateDistanceMap()
    {
        // Se buscan cada turno porque cambian entre escenas y se pueden activar muros
        wallTilemaps = FindObjectsByType<Tilemap>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .Where(t => t.CompareTag("Wall"))
            .ToArray();

        // Se crea cada turno para que los cambios en el Inspector se apliquen también en Play
        distanceMap = new DistanceMap(mapSize.x / 2, mapSize.y / 2, IsWall);
        distanceMap.Recalculate(WorldToCell(playerReference.transform.position));
    }

    public bool IsInsideMap(Enemy enemy)
    {
        return distanceMap.Contains(AnchorCell(enemy.transform.position, enemy.Size), enemy.Size);
    }

    public Vector3 GetStepDirection(Enemy enemy)
    {
        Vector2Int from = AnchorCell(enemy.transform.position, enemy.Size);
        if (distanceMap.TryGetNextStep(from, enemy.Size, enemy.CanPassWalls,
                                       anchor => IsOccupied(anchor, enemy), out Vector2Int next))
        {
            Vector2Int step = next - from;
            return new Vector3(step.x, step.y, 0);
        }
        return Vector3.zero;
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
        Vector3 center = CellCenter(cell);
        foreach (Tilemap t in wallTilemaps)
        {
            if (t.gameObject.activeInHierarchy && t.HasTile(t.WorldToCell(center))) { return true; }
        }
        return false;
    }

    private bool IsOccupied(Vector2Int anchor, Enemy self)
    {
        RectInt area = new RectInt(anchor.x, anchor.y, self.Size, self.Size);

        foreach (Enemy other in enemiesReferences)
        {
            if (other == null || other == self) { continue; }

            Vector2Int otherAnchor = AnchorCell(other.LogicalPosition, other.Size);
            if (area.Overlaps(new RectInt(otherAnchor.x, otherAnchor.y, other.Size, other.Size)))
            {
                return true;
            }
        }

        // Como hasta ahora, los objetos recogibles solo frenan a los que no atraviesan muros
        if (self.CanPassWalls) { return false; }

        foreach (Vector2Int cell in area.allPositionsWithin)
        {
            if (Physics2D.OverlapPointAll(CellCenter(cell)).Any(c => c.CompareTag("Pickup")))
            {
                return true;
            }
        }
        return false;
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
