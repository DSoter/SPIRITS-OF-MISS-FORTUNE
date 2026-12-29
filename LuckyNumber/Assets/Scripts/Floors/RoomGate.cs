using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

// Doors that a room uses. They are painted as walls, so opening them removes their tiles and closing them puts the tiles back
public class RoomGate : MonoBehaviour
{
    private readonly List<(Tilemap walls, TileChangeData tile)> tiles = new();

    public void Add(Tilemap walls, Vector3Int cell)
    {
        tiles.Add((walls, new TileChangeData(cell, walls.GetTile(cell), walls.GetColor(cell), walls.GetTransformMatrix(cell))));
    }

    public void Open()
    {
        foreach ((Tilemap walls, TileChangeData tile) in tiles) { walls.SetTile(tile.position, null); }
    }

    public void Close()
    {
        foreach ((Tilemap walls, TileChangeData tile) in tiles) { walls.SetTile(tile, false); }
    }

    // The position of an enemy is the center of all its tiles
    public bool Overlaps(Enemy enemy)
    {
        float reach = enemy.Size * 0.5f;

        return tiles.Any(door =>
        {
            Vector3 distance = door.walls.GetCellCenterWorld(door.tile.position) - enemy.transform.position;
            return Mathf.Abs(distance.x) < reach && Mathf.Abs(distance.y) < reach;
        });
    }
}
