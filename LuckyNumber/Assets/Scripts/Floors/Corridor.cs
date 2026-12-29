using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Straight corridor between the doors of two rooms, in tiles of the floor
public class Corridor
{
    private readonly Vector2Int start;    // Center of the door that it leaves from
    private readonly Vector2Int direction;
    private readonly int length;

    public Corridor(Vector2Int start, Vector2Int direction, int length)
    {
        this.start = start;
        this.direction = direction;
        this.length = length;
    }

    // Center of the door that it arrives at
    public Vector2Int End => start + direction * (length + 1);

    // Tiles that the player can walk on, with the openings of both doors
    public IEnumerable<Vector2Int> Floor => GetRows(0, length + 2, RoomDoor.Width);

    // Everything between the two rooms, walls included
    public IEnumerable<Vector2Int> Footprint => GetRows(1, length, RoomDoor.WidthWithJambs);

    public IEnumerable<Vector2Int> Walls => Footprint.Except(Floor);

    private IEnumerable<Vector2Int> GetRows(int first, int count, int width)
    {
        return Enumerable.Range(first, count)
            .SelectMany(row => RoomShape.GetDoorCells(start + direction * row, direction, width));
    }
}
