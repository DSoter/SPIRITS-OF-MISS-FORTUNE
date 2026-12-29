using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Room template in a position of the floor. Its tiles are given in tiles of the floor
public class PlacedRoom
{
    private readonly List<(Vector2Int cell, Vector2Int direction)> freeDoors;

    public RoomTemplate Template { get; }
    public Vector2Int Position { get; }
    public Corridor Entrance { get; }    // Null in the first room
    public int Depth { get; }            // Rooms crossed from the first one

    public RoomType Type => Template.Type;
    public IEnumerable<Vector2Int> Footprint => Template.Footprint.Select(cell => cell + Position);
    public IEnumerable<Vector2Int> Interior => Template.Interior.Select(cell => cell + Position);
    public IReadOnlyList<(Vector2Int cell, Vector2Int direction)> FreeDoors => freeDoors;

    public PlacedRoom(RoomTemplate template, Vector2Int position, Corridor entrance = null, int depth = 0)
    {
        Template = template;
        Position = position;
        Entrance = entrance;
        Depth = depth;

        freeDoors = template.Doors.Select(door => (template.GetCell(door) + position, door.Direction)).ToList();
        if (entrance != null) { UseDoor(entrance.End); }
    }

    public void UseDoor(Vector2Int doorCell)
    {
        freeDoors.RemoveAll(door => door.cell == doorCell);
    }

    public Vector2Int GetMarkerCell(MarkerType type)
    {
        return Template.GetCell(Template.Markers.First(marker => marker.Type == type)) + Position;
    }
}
