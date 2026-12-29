using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Rooms of a floor and the corridors that join them. It doesn't depend on the scene
public class FloorLayout
{
    private static readonly Vector2Int[] Directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

    private readonly List<PlacedRoom> rooms = new();
    private readonly HashSet<Vector2Int> usedCells = new();
    private readonly HashSet<Vector2Int> reservedCells = new();    // The used ones and those that touch them

    public IReadOnlyList<PlacedRoom> Rooms => rooms;
    public IEnumerable<Corridor> Corridors => rooms.Where(room => room.Entrance != null).Select(room => room.Entrance);

    public PlacedRoom GetRoom(RoomType type)
    {
        return rooms.First(room => room.Type == type);
    }

    public bool Fits(PlacedRoom room)
    {
        return !room.Footprint.Any(reservedCells.Contains) && !room.Entrance.Footprint.Any(usedCells.Contains);
    }

    public void Add(PlacedRoom room)
    {
        rooms.Add(room);
        Use(room.Footprint);
        if (room.Entrance != null) { Use(room.Entrance.Footprint); }
    }

    // Steps that the player needs to reach each tile from the start, without the tiles that can't be reached
    public Dictionary<Vector2Int, int> GetStepsFromStart()
    {
        HashSet<Vector2Int> floor = new(rooms.SelectMany(room => room.Interior));
        floor.UnionWith(Corridors.SelectMany(corridor => corridor.Floor));

        Vector2Int start = GetRoom(RoomType.Start).GetMarkerCell(MarkerType.PlayerStart);
        Dictionary<Vector2Int, int> steps = new() { [start] = 0 };
        Queue<Vector2Int> pending = new();
        pending.Enqueue(start);

        while (pending.Count > 0)
        {
            Vector2Int cell = pending.Dequeue();
            foreach (Vector2Int direction in Directions)
            {
                Vector2Int next = cell + direction;
                if (floor.Contains(next) && steps.TryAdd(next, steps[cell] + 1)) { pending.Enqueue(next); }
            }
        }

        return steps;
    }

    private void Use(IEnumerable<Vector2Int> cells)
    {
        foreach (Vector2Int cell in cells)
        {
            usedCells.Add(cell);
            foreach (Vector2Int near in new RectInt(cell - Vector2Int.one, Vector2Int.one * 3).allPositionsWithin)
            {
                reservedCells.Add(near);
            }
        }
    }
}
