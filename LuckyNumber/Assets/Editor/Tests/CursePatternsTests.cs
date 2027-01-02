using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CursePatternsTests
{
    private static readonly Vector2Int Player = new Vector2Int(3, 3);

    // Sala cuadrada con suelo de 0 a 9
    private static bool IsWall(Vector2Int cell) => cell.x < 0 || cell.y < 0 || cell.x > 9 || cell.y > 9;

    private static IEnumerable<Vector2Int> Floor()
    {
        for (int x = 0; x <= 9; x++) { for (int y = 0; y <= 9; y++) { yield return new Vector2Int(x, y); } }
    }

    [Test]
    public void TheCatCrossesInFrontWithoutTouchingThePlayer()
    {
        foreach (Vector2Int forward in new[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right })
        {
            List<Vector2Int> line = CursePatterns.CrossingLine(Player, forward, 5, IsWall);

            Assert.IsTrue(line.Contains(Player + forward));
            Assert.IsFalse(line.Contains(Player));
            Assert.IsFalse(line.Any(IsWall));
            Assert.AreEqual(9, line.Count);    // 3 hacia el muro cercano, el centro y 5 hacia el otro lado
        }
    }

    [Test]
    public void TheCatFindsAnotherWayIfThereIsAWallInFront()
    {
        List<Vector2Int> line = CursePatterns.CrossingLine(new Vector2Int(0, 5), Vector2Int.left, 5, IsWall);

        Assert.IsTrue(line.Count > 0);
        Assert.IsFalse(line.Any(IsWall));
    }

    [Test]
    public void TheCrowsAppearFarAndApart()
    {
        List<Vector2Int> cells = CursePatterns.Around(Player, 6, 2, Floor(), count => 0);

        Assert.AreEqual(2, cells.Count);
        foreach (Vector2Int cell in cells)
        {
            Assert.AreEqual(6, Mathf.Max(Mathf.Abs(cell.x - Player.x), Mathf.Abs(cell.y - Player.y)));
        }
        Assert.IsTrue(cells[0] != cells[1]);
    }

    [Test]
    public void TheCrowsComeCloserInASmallRoomButNeverNextToThePlayer()
    {
        Vector2Int[] small = { new Vector2Int(5, 3), new Vector2Int(4, 3), new Vector2Int(3, 4) };

        List<Vector2Int> cells = CursePatterns.Around(Player, 6, 2, small, count => 0);

        Assert.AreEqual(1, cells.Count);
        Assert.AreEqual(new Vector2Int(5, 3), cells[0]);
    }
}
