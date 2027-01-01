using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

// Sala de pruebas: pinta una sala grande y saca el enemigo elegido. Con los números se cambia de enemigo
public class TestArena : MonoBehaviour
{
    [Serializable]
    private struct ExtraAttack
    {
        public BaseDamageAbility ability;
        [UnityEngine.Range(1, 6)] public int face;
    }

    [Header("Sala")]
    [SerializeField] private GameObject roomPrefab;
    [SerializeField] private TileBase floorTile;
    [SerializeField] private TileBase wallTile;
    [SerializeField] private Vector2Int size = new Vector2Int(17, 13);

    [Header("Enemigos (teclas 1-9)")]
    [SerializeField] private Enemy[] enemies;
    [Tooltip("El que aparece al cargar la escena, empezando en 0.")]
    [SerializeField, Min(0)] private int startingEnemy;

    [Header("Jugador")]
    [SerializeField, Min(0)] private int extraHearts = 3;
    [SerializeField] private bool healEveryTurn = true;
    [SerializeField] private ExtraAttack[] extraAttacks;

    private EnemiesManager enemiesManager;
    private CharacterAbilityManager abilityManager;
    private MovingPlayer player;

    // Las casillas van desde (min) hasta (min + size - 1)
    private Vector2Int Min => new Vector2Int(-size.x / 2, -size.y / 2);

    private IEnumerator Start()
    {
        PaintRoom();
        player = FindAnyObjectByType<MovingPlayer>();
        player.transform.position = new Vector3(0.5f, Min.y + 2.5f, 0);

        yield return null;    // Los managers y el HUD ya han arrancado

        enemiesManager = GameManager.Instance.enemiesManager;
        abilityManager = GameManager.Instance.characterAbilityManager;

        GameManager.Instance.ResetProgress();    // Da los ataques iniciales
        foreach (ExtraAttack extra in extraAttacks)
        {
            if (extra.ability != null) { abilityManager.AddAttack(extra.ability, extra.face); }
        }
        if (extraHearts > 0) { abilityManager.AddMaxHealth(extraHearts); }
        enemiesManager.OnEnemiesTurnStarted += HealPlayer;

        Spawn(startingEnemy);
    }

    private void OnDestroy()
    {
        if (enemiesManager != null) { enemiesManager.OnEnemiesTurnStarted -= HealPlayer; }
    }

    private void HealPlayer()
    {
        if (healEveryTurn) { abilityManager.Heal(abilityManager.MaxHealth); }
    }

    private void PaintRoom()
    {
        Tilemap[] tilemaps = Instantiate(roomPrefab, transform).GetComponentsInChildren<Tilemap>();
        Tilemap walls = tilemaps.First(tilemap => tilemap.CompareTag("Wall"));
        Tilemap floor = tilemaps.First(tilemap => tilemap != walls);

        for (int x = -1; x <= size.x; x++)
        {
            for (int y = -1; y <= size.y; y++)
            {
                Vector3Int cell = new Vector3Int(Min.x + x, Min.y + y, 0);
                bool isBorder = x < 0 || y < 0 || x == size.x || y == size.y;
                if (isBorder) { walls.SetTile(cell, wallTile); }
                else { floor.SetTile(cell, floorTile); }
            }
        }
    }

    private void Update()
    {
        if (enemiesManager == null || Keyboard.current == null) { return; }
        if (PauseSystem.IsPaused || GameManager.Instance.IsInTransition || player.isMoving) { return; }

        for (int i = 0; i < Mathf.Min(enemies.Length, 9); i++)
        {
            if (Keyboard.current[(Key)((int)Key.Digit1 + i)].wasPressedThisFrame) { Spawn(i); }
        }
    }

    // Quita todo lo que haya y saca el enemigo en la parte de arriba
    private void Spawn(int index)
    {
        if (index < 0 || index >= enemies.Length || enemies[index] == null) { return; }

        foreach (Enemy old in enemiesManager.EnemiesReferences)
        {
            if (old == null) { continue; }
            old.gameObject.SetActive(false);
            Destroy(old.gameObject);
        }
        enemiesManager.EnemiesReferences.Clear();
        GameManager.Instance.previewManager.CleanLastPreview();

        Enemy prefab = enemies[index];
        // Los de 2x2 van centrados entre casillas
        Vector3 position = prefab.Size % 2 == 0
            ? new Vector3(0, Min.y + size.y - 3, 0)
            : new Vector3(0.5f, Min.y + size.y - 2.5f, 0);

        // Si el jugador está ahí, lo pone abajo
        if (Vector2.Distance(player.transform.position, position) < 2f) { position.y = Min.y + prefab.Size * 0.5f + 1; }

        enemiesManager.AddEnemy(Instantiate(prefab, position, Quaternion.identity));
        Physics2D.SyncTransforms();
    }

    private void OnGUI()
    {
        if (PauseSystem.IsPaused) { return; }

        string list = string.Join("\n", enemies.Select((enemy, i) => $"{i + 1}: {(enemy != null ? enemy.name : "-")}"));
        GUI.Label(new Rect(10, Screen.height - 160, 250, 150), list);
    }
}
