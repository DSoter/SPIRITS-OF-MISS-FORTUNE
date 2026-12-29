using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using Random = Unity.Mathematics.Random;

// Puts the player, the objects and the enemies in the markers of the rooms
public class FloorPopulator : MonoBehaviour
{
    [SerializeField] private Chest chestPrefab;
    [SerializeField] private Altar altarPrefab;
    [SerializeField] private Shop shopPrefab;
    [SerializeField] private Stairs stairsPrefab;

    [Tooltip("Build index of the scene that the stairs of the last floor lead to.")]
    [SerializeField] private int finalScene;

    private RunManager runManager;
    private EnemiesManager enemiesManager;

    public void Populate(IReadOnlyList<RoomTemplate> rooms)
    {
        runManager = GameManager.Instance.runManager;
        enemiesManager = GameManager.Instance.enemiesManager;

        // The boss hides the stairs when it appears, so the enemies go last
        foreach (RoomTemplate room in rooms) { PlaceObjects(room); }
        foreach (RoomTemplate room in rooms) { PlaceEnemies(room); }
    }

    private void PlaceObjects(RoomTemplate room)
    {
        foreach (RoomMarker marker in room.Markers)
        {
            Vector3 position = marker.transform.position;
            switch (marker.Type)
            {
                case MarkerType.PlayerStart: FindAnyObjectByType<MovingPlayer>().transform.position = position; break;
                case MarkerType.Chest: Instantiate(chestPrefab, position, Quaternion.identity, room.transform); break;
                case MarkerType.Altar: Instantiate(altarPrefab, position, Quaternion.identity, room.transform); break;
                case MarkerType.Shop: Instantiate(shopPrefab, position, Quaternion.identity, room.transform); break;
                case MarkerType.Stairs: PlaceStairs(position, room.transform); break;
            }
        }
    }

    private void PlaceStairs(Vector3 position, Transform room)
    {
        Stairs stairs = Instantiate(stairsPrefab, position, Quaternion.identity, room);
        stairs.onStairsInteracted.AddListener(_ => LeaveFloor());
    }

    // The next floor is generated in the same scene
    private void LeaveFloor()
    {
        SceneController sceneController = FindAnyObjectByType<SceneController>();
        if (runManager.IsLastFloor)
        {
            sceneController.ExitScene(finalScene);
            return;
        }

        runManager.AdvanceFloor();
        sceneController.ExitScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void PlaceEnemies(RoomTemplate room)
    {
        List<Enemy> enemies = new();
        HashSet<Vector2Int> freeCells = new(room.Interior);

        // The boss and those with less range go first, because they have fewer tiles to choose from
        IEnumerable<RoomMarker> markers = room.Markers
            .Where(marker => marker.SpawnsEnemy)
            .OrderByDescending(marker => marker.Size)
            .ThenBy(marker => marker.Range);

        foreach (RoomMarker marker in markers)
        {
            SpawnFromMarker(room, marker, freeCells, enemies);
        }

        if (enemies.Count > 0) { room.gameObject.AddComponent<RoomAlarm>().Initialize(room, enemies, enemiesManager); }
    }

    // Each marker gives one enemy, with the same probability for all its types
    private void SpawnFromMarker(RoomTemplate room, RoomMarker marker, HashSet<Vector2Int> freeCells, List<Enemy> enemies)
    {
        Random random = runManager.CreateRandom(RandomStream.Enemies, marker.transform.position);
        Enemy type = random.NextElement(marker.Enemies);

        Vector2Int markerCell = room.GetCell(marker);
        List<Vector2Int> cells = GetSquare(markerCell - Vector2Int.one * marker.Range, marker.Range * 2 + 1)
            .Where(freeCells.Contains)
            .ToList();

        if (cells.Count == 0)
        {
            Debug.LogWarning($"{room.name}: {marker.name} no tiene ninguna casilla libre para su enemigo.");
            return;
        }

        // The tile is the bottom left one of the enemy, and its position is the center of all of them
        Vector2Int cell = random.NextElement(cells);
        freeCells.ExceptWith(GetSquare(cell, marker.Size));
        enemies.Add(Spawn(type, room.transform.TransformPoint(cell + Vector2.one * (marker.Size * 0.5f))));
    }

    private Enemy Spawn(Enemy prefab, Vector3 position)
    {
        Enemy enemy = Instantiate(prefab, position, Quaternion.identity);
        enemy.enemiesManager = enemiesManager;
        enemiesManager.EnemiesReferences.Add(enemy);

        return enemy;
    }

    private static IEnumerable<Vector2Int> GetSquare(Vector2Int corner, int size)
    {
        foreach (Vector2Int cell in new RectInt(corner, Vector2Int.one * size).allPositionsWithin) { yield return cell; }
    }
}
