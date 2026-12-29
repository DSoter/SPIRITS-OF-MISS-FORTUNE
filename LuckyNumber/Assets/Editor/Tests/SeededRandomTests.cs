using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using Random = Unity.Mathematics.Random;

public class SeededRandomTests
{
    private const uint Seed = 12345;
    private const int Samples = 20000;
    private static readonly Vector2Int Cell = new(32, -4);

    private static List<int> Draw(Random random)
    {
        return Enumerable.Range(0, 20).Select(_ => random.NextInt(1000)).ToList();
    }

    [Test]
    public void SameData_GivesSameSequence()
    {
        Assert.AreEqual(
            Draw(SeededRandom.Create(Seed, RandomStream.Chest, 2, Cell, 1)),
            Draw(SeededRandom.Create(Seed, RandomStream.Chest, 2, Cell, 1)));
    }

    [Test]
    public void ChangingAnyData_GivesAnotherSequence()
    {
        List<List<int>> sequences = new()
        {
            Draw(SeededRandom.Create(Seed, RandomStream.Chest, 2, Cell)),
            Draw(SeededRandom.Create(Seed + 1, RandomStream.Chest, 2, Cell)),
            Draw(SeededRandom.Create(Seed, RandomStream.Shop, 2, Cell)),
            Draw(SeededRandom.Create(Seed, RandomStream.Chest, 3, Cell)),
            Draw(SeededRandom.Create(Seed, RandomStream.Chest, 2, Cell + Vector2Int.right)),
            Draw(SeededRandom.Create(Seed, RandomStream.Chest, 2, Cell + Vector2Int.up)),
            Draw(SeededRandom.Create(Seed, RandomStream.Chest, 2, Cell, 1))
        };

        Assert.AreEqual(sequences.Count, sequences.Select(sequence => string.Join(",", sequence)).Distinct().Count());
    }

    // The first draw of a refresh must not hint at the first draw of the next one
    [Test]
    public void ConsecutiveRolls_AreIndependent()
    {
        const int options = 4;
        int[,] pairs = new int[options, options];

        for (uint seed = 0; seed < Samples; seed++)
        {
            int first = SeededRandom.Create(seed, RandomStream.Shop, 2, Cell, 0).NextInt(options);
            int second = SeededRandom.Create(seed, RandomStream.Shop, 2, Cell, 1).NextInt(options);
            pairs[first, second]++;
        }

        float expected = (float)Samples / (options * options);
        foreach (int count in pairs)
        {
            Assert.AreEqual(expected, count, expected * 0.15f);
        }
    }

    [Test]
    public void WeightedIndex_RespectsTheWeights()
    {
        int[] weights = { 1, 3 };
        int[] counts = new int[weights.Length];
        Random random = SeededRandom.Create(Seed, RandomStream.Enemies, 2, Cell);

        for (int i = 0; i < Samples; i++)
        {
            counts[random.NextWeightedIndex(weights)]++;
        }

        Assert.AreEqual(0.25f, (float)counts[0] / Samples, 0.02f);
        Assert.AreEqual(0.75f, (float)counts[1] / Samples, 0.02f);
    }

    [Test]
    public void Shuffle_KeepsEveryElement()
    {
        List<int> list = Enumerable.Range(0, 25).ToList();
        Random random = SeededRandom.Create(Seed, RandomStream.Enemies, 2, Cell);

        random.Shuffle(list);

        CollectionAssert.AreEquivalent(Enumerable.Range(0, 25), list);
        CollectionAssert.AreNotEqual(Enumerable.Range(0, 25), list);
    }
}
