using System.Collections.Generic;
using UnityEngine;
using Random = Unity.Mathematics.Random;

// Random is a struct: it is received by reference so that each draw advances the generator of the caller
public static class RandomExtensions
{
    public static T NextElement<T>(this ref Random random, IReadOnlyList<T> list)
    {
        return list[random.NextInt(list.Count)];
    }

    // Both ends are included
    public static int NextInRange(this ref Random random, Vector2Int range)
    {
        return random.NextInt(range.x, range.y + 1);
    }

    // The probability of each index is its weight divided by the sum of all of them
    public static int NextWeightedIndex(this ref Random random, IReadOnlyList<int> weights)
    {
        int totalWeight = 0;
        foreach (int weight in weights)
        {
            totalWeight += weight;
        }

        int roll = random.NextInt(totalWeight);
        for (int i = 0; i < weights.Count; i++)
        {
            if (roll < weights[i]) { return i; }

            roll -= weights[i];
        }

        return weights.Count - 1;    // Only reached when every weight is zero
    }

    // Fisher - Yates shuffle
    public static void Shuffle<T>(this ref Random random, IList<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int other = random.NextInt(i + 1);
            (list[i], list[other]) = (list[other], list[i]);
        }
    }
}
