using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Tiles of a room, worked out from its walls. It doesn't depend on the scene
public class RoomShape
{
    private static readonly Vector2Int[] Directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

    private readonly HashSet<Vector2Int> walls;
    private readonly HashSet<Vector2Int> interior;
    private readonly HashSet<Vector2Int> footprint;
    private readonly RectInt bounds;

    public IReadOnlyCollection<Vector2Int> Interior => interior;
    public IReadOnlyCollection<Vector2Int> Footprint => footprint;

    // The decoration also takes up space, even outside the walls
    public RoomShape(IEnumerable<Vector2Int> wallCells, IEnumerable<Vector2Int> decorationCells)
    {
        walls = new HashSet<Vector2Int>(wallCells);
        footprint = new HashSet<Vector2Int>(walls);
        footprint.UnionWith(decorationCells);
        bounds = GetBounds(footprint);

        List<HashSet<Vector2Int>> regions = GetEnclosedRegions();
        foreach (HashSet<Vector2Int> region in regions)
        {
            footprint.UnionWith(region);
        }

        // The smaller regions are hollow columns
        interior = regions.OrderByDescending(region => region.Count).FirstOrDefault() ?? new HashSet<Vector2Int>();
    }

    public bool IsInterior(Vector2Int cell)
    {
        return interior.Contains(cell);
    }

    // The direction that points out of the room, or zero if a door doesn't fit there
    public Vector2Int GetDoorDirection(Vector2Int cell)
    {
        return Directions.FirstOrDefault(direction => FitsDoor(cell, direction));
    }

    public static IEnumerable<Vector2Int> GetDoorCells(Vector2Int cell, Vector2Int direction, int width)
    {
        Vector2Int side = new(direction.y, direction.x);
        return Enumerable.Range(-(width / 2), width).Select(offset => cell + side * offset);
    }

    private bool FitsDoor(Vector2Int cell, Vector2Int direction)
    {
        return GetDoorCells(cell, direction, RoomDoor.WidthWithJambs).All(walls.Contains)
            && GetDoorCells(cell - direction, direction, RoomDoor.Width).All(interior.Contains)
            && IsWayOutClear(cell, direction);
    }

    // The corridor leaves in a straight line, so nothing of the room can be in front of the door
    private bool IsWayOutClear(Vector2Int cell, Vector2Int direction)
    {
        for (Vector2Int next = cell + direction; bounds.Contains(next); next += direction)
        {
            if (GetDoorCells(next, direction, RoomDoor.WidthWithJambs).Any(footprint.Contains)) { return false; }
        }

        return true;
    }

    private List<HashSet<Vector2Int>> GetEnclosedRegions()
    {
        List<HashSet<Vector2Int>> regions = new();
        RectInt area = new(bounds.min - Vector2Int.one, bounds.size + Vector2Int.one * 2);    // The margin surrounds the room
        HashSet<Vector2Int> visited = FloodFill(area.min, area);

        foreach (Vector2Int cell in area.allPositionsWithin)
        {
            if (walls.Contains(cell) || visited.Contains(cell)) { continue; }

            HashSet<Vector2Int> region = FloodFill(cell, area);
            visited.UnionWith(region);
            regions.Add(region);
        }

        return regions;
    }

    // Like the characters, it doesn't pass between two walls that touch diagonally
    private HashSet<Vector2Int> FloodFill(Vector2Int start, RectInt area)
    {
        HashSet<Vector2Int> region = new() { start };
        Queue<Vector2Int> pending = new();
        pending.Enqueue(start);

        while (pending.Count > 0)
        {
            Vector2Int cell = pending.Dequeue();
            foreach (Vector2Int direction in Directions)
            {
                Vector2Int next = cell + direction;
                if (area.Contains(next) && !walls.Contains(next) && region.Add(next)) { pending.Enqueue(next); }
            }
        }

        return region;
    }

    private static RectInt GetBounds(HashSet<Vector2Int> cells)
    {
        if (cells.Count == 0) { return new RectInt(); }

        Vector2Int min = cells.Aggregate(Vector2Int.Min);
        Vector2Int max = cells.Aggregate(Vector2Int.Max);

        return new RectInt(min, max - min + Vector2Int.one);
    }
}
