using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

// Works out the shape of a room and checks that the generator can use it. It runs each time the prefab is saved
[InitializeOnLoad]
public static class RoomBaker
{
    // What each type of room exists for. It must appear once, except the enemies, that can have several markers
    private static readonly Dictionary<RoomType, MarkerType> RequiredMarkers = new()
    {
        { RoomType.Start, MarkerType.PlayerStart },
        { RoomType.Combat, MarkerType.Enemies },
        { RoomType.Chest, MarkerType.Chest },
        { RoomType.Altar, MarkerType.Altar },
        { RoomType.Shop, MarkerType.Shop },
        { RoomType.Boss, MarkerType.Boss },
        { RoomType.Exit, MarkerType.Stairs }
    };

    static RoomBaker()
    {
        PrefabStage.prefabSaving += OnPrefabSaving;
    }

    private static void OnPrefabSaving(GameObject prefab)
    {
        if (prefab.TryGetComponent(out RoomTemplate room)) { Bake(room); }
    }

    public static void Bake(RoomTemplate room)
    {
        SnapToGrid(room, room.Doors);
        SnapToGrid(room, room.Markers);

        ILookup<bool, Tilemap> tilemaps = room.GetComponentsInChildren<Tilemap>().ToLookup(tilemap => tilemap.CompareTag("Wall"));
        RoomShape shape = new(GetCells(room, tilemaps[true]), GetCells(room, tilemaps[false]));

        List<string> errors = new();
        if (shape.Interior.Count == 0)
        {
            errors.Add("La sala no está cerrada: hay un hueco en los muros. Píntala entera, también donde van las puertas.");
        }
        else
        {
            CheckDoors(room, shape, errors);
            CheckMarkers(room, shape, errors);
        }

        room.SetShape(shape.Footprint, shape.Interior, errors);
        EditorUtility.SetDirty(room);
    }

    private static void SnapToGrid(RoomTemplate room, IEnumerable<Component> elements)
    {
        foreach (Component element in elements)
        {
            Vector2 center = room.GetCell(element) + new Vector2(0.5f, 0.5f);
            element.transform.position = room.transform.TransformPoint(center);
        }
    }

    private static IEnumerable<Vector2Int> GetCells(RoomTemplate room, IEnumerable<Tilemap> tilemaps)
    {
        foreach (Tilemap tilemap in tilemaps)
        {
            Vector2Int offset = Vector2Int.RoundToInt(room.transform.InverseTransformPoint(tilemap.transform.position));

            foreach (Vector3Int cell in tilemap.cellBounds.allPositionsWithin)
            {
                if (tilemap.HasTile(cell)) { yield return (Vector2Int)cell + offset; }
            }
        }
    }

    private static void CheckDoors(RoomTemplate room, RoomShape shape, List<string> errors)
    {
        RoomDoor[] doors = room.Doors;
        int minDoors = GetMinDoors(room.Type);
        if (doors.Length < minDoors) { errors.Add($"Faltan puertas: una sala {room.Type} necesita al menos {minDoors}."); }

        HashSet<Vector2Int> usedCells = new();
        foreach (RoomDoor door in doors)
        {
            Vector2Int cell = room.GetCell(door);
            door.Direction = shape.GetDoorDirection(cell);
            EditorUtility.SetDirty(door);

            if (door.Direction == Vector2Int.zero)
            {
                errors.Add($"{door.name}: no cabe en {cell}. Necesita {RoomDoor.WidthWithJambs} muros seguidos en línea recta, suelo por dentro y nada delante por fuera.");
                continue;
            }

            foreach (Vector2Int doorCell in RoomShape.GetDoorCells(cell, door.Direction, RoomDoor.WidthWithJambs))
            {
                if (usedCells.Add(doorCell) || room.Type == RoomType.Exit) { continue; }    // Only one door of the exit is opened

                errors.Add($"{door.name}: está demasiado cerca de otra puerta.");
                break;
            }
        }
    }

    // The boss is always between the rest of the floor and the exit
    private static int GetMinDoors(RoomType type)
    {
        return type == RoomType.Boss ? 2 : 1;
    }

    private static void CheckMarkers(RoomTemplate room, RoomShape shape, List<string> errors)
    {
        RoomMarker[] markers = room.Markers;
        MarkerType required = RequiredMarkers[room.Type];

        int requiredCount = markers.Count(marker => marker.Type == required);
        if (requiredCount == 0)
        {
            errors.Add($"Falta el marcador {required}, obligatorio en una sala {room.Type}.");
        }
        else if (requiredCount > 1 && required != MarkerType.Enemies)
        {
            errors.Add($"Solo puede haber un marcador {required}.");
        }

        foreach (RoomMarker marker in markers)
        {
            RectInt area = new(room.GetCell(marker), Vector2Int.one * marker.Size);
            if (!AllInterior(shape, area))
            {
                errors.Add($"{marker.name}: está sobre un muro o fuera de la sala.");
            }

            if (!IsAllowed(marker.Type, room.Type, required))
            {
                errors.Add($"{marker.name}: una sala {room.Type} no admite marcadores {marker.Type}.");
            }

            if (marker.SpawnsEnemy) { CheckEnemies(marker, errors); }
        }
    }

    private static void CheckEnemies(RoomMarker marker, List<string> errors)
    {
        if (marker.Enemies.Count == 0)
        {
            errors.Add($"{marker.name}: no tiene ningún enemigo marcado. Marca al menos uno en su Inspector.");
        }

        if (marker.Enemies.Any(enemy => enemy == null))
        {
            errors.Add($"{marker.name}: hay un hueco vacío en su lista de enemigos.");
        }

        if (marker.Enemies.Distinct().Count() < marker.Enemies.Count)
        {
            errors.Add($"{marker.name}: hay enemigos repetidos en su lista.");
        }

        foreach (Enemy enemy in marker.Enemies.Where(enemy => enemy != null && enemy.Size != marker.Size))
        {
            errors.Add($"{marker.name}: {enemy.name} no puede ir en un marcador {marker.Type}. Los jefes van en los marcadores Boss, y los demás en los Enemies.");
        }
    }

    private static bool AllInterior(RoomShape shape, RectInt area)
    {
        foreach (Vector2Int cell in area.allPositionsWithin)
        {
            if (!shape.IsInterior(cell)) { return false; }
        }

        return true;
    }

    // Any room can have enemies, except the one where the player appears
    private static bool IsAllowed(MarkerType marker, RoomType room, MarkerType required)
    {
        return marker == required || (marker == MarkerType.Enemies && room != RoomType.Start);
    }
}
