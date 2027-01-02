using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

// Sala de pruebas. Q y E cambian de sala y R la repite.
// C abre el panel de amuletos y maldiciones, y N adelanta los que van por turnos o por enemigos.
// En la sala de boss los números eligen el enemigo; en las demás, la dificultad (el piso)
public class TestArena : MonoBehaviour
{
    [Serializable]
    private struct ExtraAttack
    {
        public BaseDamageAbility ability;
        [UnityEngine.Range(1, 6)] public int face;
    }

    [Header("Sala de boss")]
    [SerializeField] private GameObject roomPrefab;
    [SerializeField] private TileBase floorTile;
    [SerializeField] private TileBase wallTile;
    [SerializeField] private Vector2Int size = new Vector2Int(17, 13);

    [Header("Enemigos de la sala de boss (teclas 1-9)")]
    [SerializeField] private Enemy[] enemies;
    [Tooltip("El que aparece al cargar la escena, empezando en 0.")]
    [SerializeField, Min(0)] private int startingEnemy;

    [Header("Salas con enemigos")]
    [SerializeField] private RoomTemplate[] rooms;
    [SerializeField] private DifficultyTable difficulty;

    [Header("Panel de amuletos (tecla C)")]
    [Tooltip("Salen todos los amuletos y maldiciones del glosario.")]
    [SerializeField] private GlossaryData glossary;
    [SerializeField] private TMP_FontAsset font;

    [Header("Jugador")]
    [SerializeField, Min(0)] private int extraHearts = 3;
    [SerializeField] private bool healEveryTurn = true;
    [SerializeField] private ExtraAttack[] extraAttacks;

    private EnemiesManager enemiesManager;
    private CharacterAbilityManager abilityManager;
    private MovingPlayer player;
    private TestAmuletPanel amuletPanel;

    private GameObject currentRoom;
    private int roomIndex;        // 0 es la de boss; el resto, rooms[roomIndex - 1]
    private int enemyIndex;
    private int level;
    private readonly System.Random random = new System.Random();
    private string enemySummary = "";

    // Las casillas van desde (min) hasta (min + size - 1)
    private Vector2Int Min => new Vector2Int(-size.x / 2, -size.y / 2);

    // Lo que se consigue o se derrota aquí no cuenta para el glosario
    private void Awake() => Discovery.IsRecording = false;

    private IEnumerator Start()
    {
        player = FindAnyObjectByType<MovingPlayer>();
        BuildBossRoom();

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

        enemyIndex = startingEnemy;
        Spawn(enemyIndex);
    }

    private void OnDestroy()
    {
        Discovery.IsRecording = true;
        if (enemiesManager != null) { enemiesManager.OnEnemiesTurnStarted -= HealPlayer; }
    }

    private void HealPlayer()
    {
        if (healEveryTurn) { abilityManager.Heal(abilityManager.MaxHealth); }
    }

    private void BuildBossRoom()
    {
        currentRoom = Instantiate(roomPrefab, transform);
        player.transform.position = new Vector3(0.5f, Min.y + 2.5f, 0);

        Tilemap[] tilemaps = currentRoom.GetComponentsInChildren<Tilemap>();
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

        if (Keyboard.current.qKey.wasPressedThisFrame) { ChangeRoom(-1); }
        else if (Keyboard.current.eKey.wasPressedThisFrame) { ChangeRoom(1); }
        else if (Keyboard.current.rKey.wasPressedThisFrame) { LoadRoom(); }

        if (Keyboard.current.cKey.wasPressedThisFrame) { ToggleAmuletPanel(); }
        if (Keyboard.current.nKey.wasPressedThisFrame) { GameManager.Instance.amuletManager.HurryAll(); }

        int options = roomIndex == 0 ? enemies.Length : difficulty.LevelCount;
        for (int i = 0; i < Mathf.Min(options, 9); i++)
        {
            if (!Keyboard.current[(Key)((int)Key.Digit1 + i)].wasPressedThisFrame) { continue; }

            if (roomIndex == 0)
            {
                enemyIndex = i;
                Spawn(enemyIndex);
            }
            else
            {
                level = i;
                LoadRoom();
            }
        }
    }

    private void ToggleAmuletPanel()
    {
        if (amuletPanel != null)
        {
            amuletPanel.gameObject.SetActive(!amuletPanel.gameObject.activeSelf);
            return;
        }

        Transform canvas = FindAnyObjectByType<AmuletHUD>().GetComponentInParent<Canvas>().rootCanvas.transform;
        amuletPanel = TestAmuletPanel.Create(canvas, glossary, font,
            (() => healEveryTurn ? "Curar cada turno: SI" : "Curar cada turno: NO", () => healEveryTurn = !healEveryTurn),
            (() => "Perder 1 corazon", HurtPlayer),
            (() => "Adelantar (N)", GameManager.Instance.amuletManager.HurryAll),
            (() => "Quitar todos", TestAmuletPanel.RemoveAll));
    }

    // Para probar los que curan o protegen. Nunca lo mata
    private void HurtPlayer()
    {
        if (abilityManager.ActualHealth > 1) { abilityManager.TakeDamage(1); }
    }

    private void ChangeRoom(int step)
    {
        int count = rooms.Length + 1;
        roomIndex = (roomIndex + step + count) % count;
        LoadRoom();
    }

    // Monta de cero la sala actual, con el jugador en la entrada
    private void LoadRoom()
    {
        ClearEnemies();

        // Se desactiva antes para que sus muros dejen de contar ya
        currentRoom.SetActive(false);
        Destroy(currentRoom);
        abilityManager.Heal(abilityManager.MaxHealth);

        if (roomIndex == 0)
        {
            BuildBossRoom();
            Spawn(enemyIndex);
            return;
        }

        RoomTemplate room = Instantiate(rooms[roomIndex - 1], transform);
        currentRoom = room.gameObject;

        // Entra por la puerta de abajo
        RoomDoor entrance = room.Doors.First(door => door.Direction == Vector2Int.down);
        player.transform.position = entrance.transform.position + Vector3.up;

        SpawnEncounter(room);
    }

    private void SpawnEncounter(RoomTemplate room)
    {
        List<RoomMarker> markers = room.Markers
            .Where(marker => marker.Type == MarkerType.Enemies)
            .OrderBy(_ => random.Next())
            .ToList();
        List<Enemy> encounter = difficulty.Compose(level, markers.Count, random);

        for (int i = 0; i < encounter.Count; i++)
        {
            enemiesManager.AddEnemy(Instantiate(encounter[i], markers[i].transform.position, Quaternion.identity));
        }
        Physics2D.SyncTransforms();

        int total = encounter.Sum(difficulty.Weight);
        string names = string.Join(", ", encounter.GroupBy(enemy => enemy.name).Select(group => $"{group.Count()} {group.Key}"));
        enemySummary = $"Peso {total}/{difficulty.Budget(level)}: {names}";
    }

    private void ClearEnemies()
    {
        foreach (Enemy old in enemiesManager.EnemiesReferences)
        {
            if (old == null) { continue; }
            old.gameObject.SetActive(false);
            Destroy(old.gameObject);
        }
        enemiesManager.EnemiesReferences.Clear();
        GameManager.Instance.amuletManager.CancelPrepared();    // Sus casillas eran de lo que había antes
        GameManager.Instance.previewManager.CleanLastPreview();
    }

    // Sala de boss: quita todo lo que haya y saca el enemigo en la parte de arriba
    private void Spawn(int index)
    {
        if (index < 0 || index >= enemies.Length || enemies[index] == null) { return; }

        ClearEnemies();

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
        if (PauseSystem.IsPaused || difficulty == null) { return; }

        string text;
        if (roomIndex == 0)
        {
            string list = string.Join("\n", enemies.Select((enemy, i) => $"{i + 1}: {(enemy != null ? enemy.name : "-")}"));
            text = $"Sala de boss\n{list}";
        }
        else
        {
            text = $"Sala {rooms[roomIndex - 1].name}\nDificultad: piso {level + 1}  (teclas 1-{difficulty.LevelCount})\n{enemySummary}";
        }
        text += "\nQ / E: cambiar de sala    R: repetir\nC: amuletos y maldiciones    N: adelantarlos";

        float height = (text.Count(c => c == '\n') + 1) * 18;
        GUI.Label(new Rect(10, Screen.height - height - 10, 600, height), text);
    }
}
