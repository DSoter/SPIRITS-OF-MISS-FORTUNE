using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class HorseshoeTests
{
    private static BaseDamageAbility.TileAffected Tile(float x, float y) =>
        new BaseDamageAbility.TileAffected { coordX = x, coordY = y, damagePoint = 1 };

    // The same as SOs/Abilities/HorseHoeAttack
    private static readonly BaseDamageAbility.TileAffected[] Shape =
    {
        Tile(2, 1), Tile(2, 0), Tile(2, -1), Tile(1, -1), Tile(1, 1), Tile(0, 1), Tile(0, -1)
    };

    [Test]
    public void ItClosesInFrontAndOpensBehind()
    {
        Vector3 player = new Vector3(0.5f, 0.5f, 0);
        foreach (Vector3 direction in new[] { Vector3.up, Vector3.down, Vector3.left, Vector3.right })
        {
            List<BaseDamageAbility.TileAffected> tiles = Horseshoe.PlaceTiles(Shape, player, direction, 1);
            bool Hits(int forward) => tiles.Any(tile =>
                tile.coordX == player.x + direction.x * forward && tile.coordY == player.y + direction.y * forward);

            Assert.IsTrue(Hits(2));
            Assert.IsFalse(Hits(0));
            Assert.IsFalse(Hits(-1));
            Assert.AreEqual(7, tiles.Select(tile => (tile.coordX, tile.coordY)).Distinct().Count());
        }
    }

    [Test]
    public void EachStackAddsItsDamage()
    {
        Assert.IsTrue(Horseshoe.PlaceTiles(Shape, Vector3.zero, Vector3.up, 3).All(tile => tile.damagePoint == 3));
    }
}
