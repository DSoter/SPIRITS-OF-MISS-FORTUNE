using System;
using System.Linq;
using NUnit.Framework;

public class EncounterComposerTests
{
    // Crow, Skeleton, SunChaman, Charger y Goliat
    private static readonly int[] Weights = { 1, 2, 3, 5, 6 };

    [TestCase(8, 3)]
    [TestCase(14, 5)]
    [TestCase(22, 6)]
    public void SpendsTheWholeBudgetWithoutGoingOver(int budget, int maxWeight)
    {
        for (int seed = 0; seed < 200; seed++)
        {
            for (int slots = 5; slots <= 6; slots++)
            {
                var result = EncounterComposer.Compose(Weights, budget, maxWeight, slots, new Random(seed));

                Assert.AreEqual(budget, result.Sum(i => Weights[i]), $"seed {seed}, slots {slots}");
                Assert.That(result.Count, Is.InRange(3, slots));
                Assert.IsTrue(result.All(i => Weights[i] <= maxWeight));
            }
        }
    }

    [Test]
    public void NothingFitsGivesAnEmptyRoom()
    {
        Assert.IsEmpty(EncounterComposer.Compose(Weights, 10, 0, 5, new Random(0)));
    }
}
