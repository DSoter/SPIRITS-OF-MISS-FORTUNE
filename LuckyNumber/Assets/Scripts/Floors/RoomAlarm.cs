using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Keeps the enemies of a room asleep until the player enters it
public class RoomAlarm : MonoBehaviour
{
    private RoomTemplate room;
    private HashSet<Vector2Int> interior;
    private List<Enemy> enemies;
    private EnemiesManager enemiesManager;    // It outlives the scene, so its event has to be released

    public void Initialize(RoomTemplate alarmRoom, List<Enemy> roomEnemies, EnemiesManager manager)
    {
        room = alarmRoom;
        interior = new HashSet<Vector2Int>(room.Interior);
        enemies = roomEnemies;
        enemiesManager = manager;

        foreach (Enemy enemy in enemies) { enemy.IsAwake = false; }
        enemiesManager.OnEnemiesTurnStarted += WakeUpIfPlayerEntered;
    }

    private void OnDestroy()
    {
        if (enemiesManager != null) { enemiesManager.OnEnemiesTurnStarted -= WakeUpIfPlayerEntered; }
    }

    private void WakeUpIfPlayerEntered()
    {
        if (!interior.Contains(room.GetCell(enemiesManager.PlayerReference))) { return; }

        foreach (Enemy enemy in enemies.Where(enemy => enemy != null)) { enemy.IsAwake = true; }
        Destroy(this);
    }
}
