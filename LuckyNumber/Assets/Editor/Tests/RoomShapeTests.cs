using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class RoomShapeTests
{
    // The first row is the highest one, like in the scene. # is a wall and . is decoration
    private static RoomShape Parse(params string[] rows)
    {
        List<Vector2Int> walls = new();
        List<Vector2Int> decoration = new();

        for (int row = 0; row < rows.Length; row++)
        {
            for (int x = 0; x < rows[row].Length; x++)
            {
                Vector2Int cell = new(x, rows.Length - 1 - row);
                if (rows[row][x] == '#') { walls.Add(cell); }
                if (rows[row][x] == '.') { decoration.Add(cell); }
            }
        }

        return new RoomShape(walls, decoration);
    }

    private static readonly string[] Square =
    {
        "#######",
        "#     #",
        "#     #",
        "#     #",
        "#     #",
        "#     #",
        "#######"
    };

    [Test]
    public void ClosedRoom_HasInteriorAndFootprint()
    {
        RoomShape shape = Parse(Square);

        Assert.AreEqual(25, shape.Interior.Count);
        Assert.AreEqual(49, shape.Footprint.Count);
    }

    [Test]
    public void DiagonalWalls_CloseTheRoom()
    {
        RoomShape shape = Parse(
            "  #  ",
            " # # ",
            "#   #",
            " # # ",
            "  #  ");

        Assert.AreEqual(5, shape.Interior.Count);
    }

    [Test]
    public void RoomWithAGap_HasNoInterior()
    {
        RoomShape shape = Parse(
            "### ###",
            "#     #",
            "#     #",
            "#######");

        Assert.AreEqual(0, shape.Interior.Count);
    }

    [Test]
    public void HollowColumn_IsNotInterior()
    {
        RoomShape shape = Parse(
            "#######",
            "#     #",
            "#  #  #",
            "# # # #",
            "#  #  #",
            "#     #",
            "#######");

        Assert.IsFalse(shape.IsInterior(new Vector2Int(3, 3)));
        Assert.IsTrue(shape.IsInterior(new Vector2Int(1, 1)));
        Assert.AreEqual(49, shape.Footprint.Count);
    }

    [Test]
    public void DecorationOutside_BelongsToTheFootprint()
    {
        RoomShape shape = Parse(Square.Select((row, index) => index == 0 ? row + "  ." : row).ToArray());

        Assert.IsTrue(shape.Footprint.Contains(new Vector2Int(9, 6)));
        Assert.IsFalse(shape.IsInterior(new Vector2Int(9, 6)));
    }

    [Test]
    public void Doors_PointOutwards()
    {
        RoomShape shape = Parse(Square);

        Assert.AreEqual(Vector2Int.up, shape.GetDoorDirection(new Vector2Int(3, 6)));
        Assert.AreEqual(Vector2Int.down, shape.GetDoorDirection(new Vector2Int(3, 0)));
        Assert.AreEqual(Vector2Int.left, shape.GetDoorDirection(new Vector2Int(0, 3)));
        Assert.AreEqual(Vector2Int.right, shape.GetDoorDirection(new Vector2Int(6, 3)));
    }

    [Test]
    public void DoorNextToACorner_DoesNotFit()
    {
        Assert.AreEqual(Vector2Int.zero, Parse(Square).GetDoorDirection(new Vector2Int(1, 6)));
    }

    [Test]
    public void DoorWithSomethingInFront_DoesNotFit()
    {
        string[] rows = Square.Select((row, index) => index == 3 ? row + "  ." : row).ToArray();

        Assert.AreEqual(Vector2Int.zero, Parse(rows).GetDoorDirection(new Vector2Int(6, 3)));
    }
}
