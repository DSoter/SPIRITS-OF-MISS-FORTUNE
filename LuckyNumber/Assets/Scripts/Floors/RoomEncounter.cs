using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The enemies of a room sleep until the player enters it. Then the room closes until they all die
public class RoomEncounter : MonoBehaviour
{
    private RoomTemplate room;
    private RoomGate gate;
    private HashSet<Vector2Int> interior;
    private List<Enemy> enemies;
    private EnemiesManager enemiesManager;    // It outlives the scene, so its event has to be released

    private IEnumerable<Enemy> LivingEnemies => enemies.Where(enemy => enemy != null && !enemy.IsDead);

    public void Initialize(RoomTemplate encounterRoom, List<Enemy> roomEnemies, EnemiesManager manager)
    {
        room = encounterRoom;
        gate = room.GetComponent<RoomGate>();
        interior = new HashSet<Vector2Int>(room.Interior);
        enemies = roomEnemies;
        enemiesManager = manager;

        foreach (Enemy enemy in enemies) { enemy.IsAwake = false; }
        enemiesManager.OnEnemiesTurnStarted += CloseIfPlayerEntered;
    }

    private void Update()
    {
        if (LivingEnemies.Any()) { return; }

        gate.Open();
        Destroy(this);
    }

    private void OnDestroy()
    {
        StopWaiting();
    }

    private void CloseIfPlayerEntered()
    {
        if (!IsInside(enemiesManager.PlayerReference)) { return; }

        foreach (Enemy enemy in LivingEnemies) { enemy.IsAwake = true; }
        if (!CanClose()) { return; }

        gate.Close();
        StopWaiting();
    }

    // An enemy hurt from outside may have left the room or be in the door. It follows the player, so it is checked again every turn
    private bool CanClose()
    {
        return LivingEnemies.Any()
            && LivingEnemies.All(IsInside)
            && !enemiesManager.EnemiesReferences.Any(gate.Overlaps);
    }

    private void StopWaiting()
    {
        if (enemiesManager != null) { enemiesManager.OnEnemiesTurnStarted -= CloseIfPlayerEntered; }
    }

    private bool IsInside(Component element)
    {
        return interior.Contains(room.GetCell(element));
    }
}
