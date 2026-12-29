using UnityEngine;
using Random = Unity.Mathematics.Random;

// Creates the random generator of a single draw from the seed of the run and the data that identifies the draw
public static class SeededRandom
{
    private const uint Increment = 0x9E3779B9;

    // The roll tells apart the successive draws of the same object, like the refreshes of a shop
    public static Random Create(uint runSeed, RandomStream stream, int floor, Vector2Int cell, int roll = 0)
    {
        uint hash = Mix(runSeed);
        hash = Combine(hash, (uint)stream);
        hash = Combine(hash, (uint)floor);
        hash = Combine(hash, (uint)cell.x);
        hash = Combine(hash, (uint)cell.y);
        hash = Combine(hash, (uint)roll);

        return new Random(hash == 0 ? Increment : hash);    // The generator doesn't accept zero
    }

    private static uint Combine(uint hash, uint value)
    {
        return Mix(unchecked(hash + value + Increment));
    }

    // Finalizer of MurmurHash3: similar inputs, like consecutive floors, give unrelated outputs
    private static uint Mix(uint value)
    {
        unchecked
        {
            value ^= value >> 16;
            value *= 0x85EBCA6B;
            value ^= value >> 13;
            value *= 0xC2B2AE35;
            value ^= value >> 16;
        }

        return value;
    }
}
