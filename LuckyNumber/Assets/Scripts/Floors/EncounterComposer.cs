using System;
using System.Collections.Generic;
using System.Linq;

// Elige los enemigos de una sala según sus pesos y los puntos de dificultad que se pueden gastar
public static class EncounterComposer
{
    // Devuelve índices de weights: como mucho uno por hueco, sin pasarse del presupuesto y sobrando lo mínimo posible
    public static List<int> Compose(IReadOnlyList<int> weights, int budget, int maxWeight, int slots, Random random)
    {
        int[] allowed = Enumerable.Range(0, weights.Count).Where(i => weights[i] > 0 && weights[i] <= maxWeight).ToArray();
        bool[,] reachable = ReachableSums(weights, allowed, budget, slots);

        // El mayor total que se puede formar
        int remaining = budget;
        while (remaining > 0 && !reachable[slots, remaining]) { remaining--; }

        List<int> result = new List<int>();
        for (int slot = slots; remaining > 0; slot--)
        {
            // Solo los que permiten completar el total con los huecos que quedan
            int[] candidates = allowed.Where(i => weights[i] <= remaining && reachable[slot - 1, remaining - weights[i]]).ToArray();
            int chosen = candidates[random.Next(candidates.Length)];
            result.Add(chosen);
            remaining -= weights[chosen];
        }
        return result;
    }

    // [n, total]: si se puede sumar exactamente total con n enemigos como mucho
    private static bool[,] ReachableSums(IReadOnlyList<int> weights, int[] allowed, int budget, int slots)
    {
        bool[,] reachable = new bool[slots + 1, budget + 1];
        reachable[0, 0] = true;
        for (int n = 1; n <= slots; n++)
        {
            for (int total = 0; total <= budget; total++)
            {
                reachable[n, total] = reachable[n - 1, total]
                    || allowed.Any(i => weights[i] <= total && reachable[n - 1, total - weights[i]]);
            }
        }
        return reachable;
    }
}
