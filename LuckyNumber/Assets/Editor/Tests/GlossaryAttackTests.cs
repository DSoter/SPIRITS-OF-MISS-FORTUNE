using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class GlossaryAttackTests
{
    private static BaseDamageAbility.TileAffected Tile(float x, float y) =>
        new BaseDamageAbility.TileAffected { coordX = x, coordY = y, damagePoint = 1 };

    [Test]
    public void ForwardIsUp()
    {
        var attack = GlossaryAttack.FromTiles("", new[] { Tile(2, 0), Tile(0, 1) });

        CollectionAssert.AreEquivalent(new[] { new Vector2Int(0, 2), new Vector2Int(-1, 0) }, attack.Cells.Select(c => c.cell));
    }

    [Test]
    public void BigBodiesUseHalfCoordinates()
    {
        // Justo delante de la mitad derecha de un enemigo de 2x2
        var attack = GlossaryAttack.FromTiles("", new[] { Tile(1.5f, -0.5f) }, 2);

        Assert.AreEqual(new Vector2Int(1, 2), attack.Cells[0].cell);
    }
}
