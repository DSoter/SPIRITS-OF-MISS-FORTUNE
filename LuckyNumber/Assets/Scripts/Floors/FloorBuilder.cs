using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

// Generates the floor of the scene when it starts: tiles, rooms and what each room has
[RequireComponent(typeof(FloorPopulator))]
public class FloorBuilder : MonoBehaviour
{
    [SerializeField] private FloorDefinition definition;

    [Header("Scene")]
    [SerializeField] private Grid grid;
    [SerializeField] private Tilemap corridorWalls;

    // Tilemaps with the same name are joined in one, so the walls of rooms and corridors connect
    private readonly Dictionary<string, Tilemap> tilemaps = new();

    private void Start()
    {
        RunManager runManager = GameManager.Instance.runManager;
        FloorLayout layout = new FloorLayoutGenerator(definition)
            .Generate(attempt => runManager.CreateRandom(RandomStream.Layout, Vector3.zero, attempt));

        Build(layout);
    }

    private void Build(FloorLayout layout)
    {
        foreach (Tilemap tilemap in grid.GetComponentsInChildren<Tilemap>())
        {
            tilemaps.Add(tilemap.name, tilemap);
        }

        HashSet<Vector2Int> corridorFloor = layout.Corridors.SelectMany(corridor => corridor.Floor).ToHashSet();
        List<RoomTemplate> rooms = new();

        foreach (PlacedRoom placed in layout.Rooms)
        {
            RoomTemplate room = BuildRoom(placed);
            OpenDoors(room, placed.Footprint.Where(corridorFloor.Contains));
            rooms.Add(room);
        }

        foreach (Corridor corridor in layout.Corridors) { BuildWalls(corridor); }

        GetComponent<FloorPopulator>().Populate(rooms);
    }

    private RoomTemplate BuildRoom(PlacedRoom placed)
    {
        RoomTemplate room = Instantiate(placed.Template, (Vector2)placed.Position, Quaternion.identity, transform);

        foreach (Tilemap source in room.GetComponentsInChildren<Tilemap>())
        {
            CopyTiles(source, GetFloorTilemap(source));
            Destroy(source.gameObject);
        }

        return room;
    }

    private Tilemap GetFloorTilemap(Tilemap source)
    {
        if (tilemaps.TryGetValue(source.name, out Tilemap tilemap)) { return tilemap; }

        tilemap = Instantiate(source, grid.transform);
        tilemap.name = source.name;
        tilemap.transform.localPosition = Vector3.zero;
        tilemap.ClearAllTiles();
        tilemaps.Add(tilemap.name, tilemap);

        return tilemap;
    }

    private static void CopyTiles(Tilemap source, Tilemap target)
    {
        foreach (Vector3Int cell in source.cellBounds.allPositionsWithin)
        {
            if (!source.HasTile(cell)) { continue; }

            Vector3Int targetCell = target.WorldToCell(source.GetCellCenterWorld(cell));
            target.SetTile(new TileChangeData(targetCell, source.GetTile(cell), source.GetColor(cell), source.GetTransformMatrix(cell)), false);
        }
    }

    private void OpenDoors(RoomTemplate room, IEnumerable<Vector2Int> doorCells)
    {
        RoomGate gate = room.gameObject.AddComponent<RoomGate>();
        List<Tilemap> wallTilemaps = tilemaps.Values.Where(tilemap => tilemap.CompareTag("Wall")).ToList();

        foreach (Vector3Int cell in doorCells.Select(cell => (Vector3Int)cell))
        {
            foreach (Tilemap walls in wallTilemaps.Where(walls => walls.HasTile(cell))) { gate.Add(walls, cell); }
        }

        gate.Open();
    }

    private void BuildWalls(Corridor corridor)
    {
        foreach (Vector2Int cell in corridor.Walls)
        {
            corridorWalls.SetTile((Vector3Int)cell, definition.CorridorWall);
        }
    }
}
