using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class AttackPatternsTests
{
    private static readonly Vector2Int[] Steps = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
    private static readonly Vector2Int Player = new Vector2Int(3, -2);

    [Test]
    public void Diagonals_CanBeDodgedWithAnyStep()
    {
        CheckEveryStepIsSafe(AttackPatterns.Diagonals(Player, 4).ToList());
    }

    [Test]
    public void Diamond_CanBeDodgedWithAnyStep()
    {
        CheckEveryStepIsSafe(AttackPatterns.Diamond(Player).ToList());
    }

    [Test]
    public void Checker_ForcesAStep()
    {
        CheckEveryStepIsSafe(AttackPatterns.Checker(Vector2Int.zero, 3, Player).ToList());
    }

    [Test]
    public void Ring_SurroundsTheBody()
    {
        List<Vector2Int> ring = AttackPatterns.Ring(Vector2Int.zero, 2, 1).ToList();

        Assert.AreEqual(12, ring.Distinct().Count());
        Assert.IsFalse(ring.Contains(new Vector2Int(1, 1)));
    }

    [Test]
    public void Slam_StartsInFrontOfTheBody()
    {
        CollectionAssert.AreEquivalent(
            new[] { new Vector2Int(2, 0), new Vector2Int(2, 1) },
            AttackPatterns.Slam(Vector2Int.zero, 2, Vector2Int.right, 1));
    }

    // Una sala de 5x5 rodeada por un muro de una casilla, sin nada detrás
    [Test]
    public void Reachable_StaysInsideTheRoom()
    {
        bool IsWall(Vector2Int cell) => Mathf.Max(Mathf.Abs(cell.x), Mathf.Abs(cell.y)) == 3;

        Assert.AreEqual(25, AttackPatterns.Reachable(Vector2Int.zero, 16, IsWall).Count);
    }

    private static void CheckEveryStepIsSafe(List<Vector2Int> cells)
    {
        Assert.IsTrue(cells.Contains(Player));
        foreach (Vector2Int step in Steps) { Assert.IsFalse(cells.Contains(Player + step), $"{step}"); }
    }
}
