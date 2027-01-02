using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Casillas de las maldiciones. Sin estado, para poder probarlas con tests
public static class CursePatterns
{
    // La línea que corta el paso justo delante del jugador, ordenada de un extremo al otro.
    // Si delante hay un muro, corta por otro lado
    public static List<Vector2Int> CrossingLine(Vector2Int player, Vector2Int forward, int reach, System.Func<Vector2Int, bool> isWall)
    {
        Vector2Int side = new Vector2Int(forward.y, forward.x);
        Vector2Int[] directions = { forward, side, side * -1, forward * -1 };

        foreach (Vector2Int direction in directions)
        {
            Vector2Int center = player + direction;
            if (isWall(center)) { continue; }

            Vector2Int along = new Vector2Int(direction.y, direction.x);
            List<Vector2Int> line = Walk(center, along * -1, reach, isWall);
            line.Reverse();
            line.Add(center);
            line.AddRange(Walk(center, along, reach, isWall));
            return line;
        }
        return new List<Vector2Int>();
    }

    private static List<Vector2Int> Walk(Vector2Int start, Vector2Int step, int reach, System.Func<Vector2Int, bool> isWall)
    {
        List<Vector2Int> cells = new List<Vector2Int>();
        for (int i = 1; i <= reach && !isWall(start + step * i); i++) { cells.Add(start + step * i); }
        return cells;
    }

    // Casillas libres a esa distancia del jugador, lo más separadas posible. Si no caben, más cerca, pero nunca pegadas a él
    public static List<Vector2Int> Around(Vector2Int player, int radius, int count, IEnumerable<Vector2Int> freeCells, System.Func<int, int> randomIndex)
    {
        List<Vector2Int> result = new List<Vector2Int>();
        ILookup<int, Vector2Int> byDistance = freeCells.ToLookup(cell => Distance(cell, player));

        for (int distance = radius; distance >= 2 && result.Count < count; distance--)
        {
            List<Vector2Int> candidates = byDistance[distance].ToList();
            while (candidates.Count > 0 && result.Count < count)
            {
                Vector2Int chosen = result.Count == 0
                    ? candidates[randomIndex(candidates.Count)]
                    : candidates.OrderByDescending(cell => result.Min(other => Distance(cell, other))).First();
                result.Add(chosen);
                candidates.Remove(chosen);
            }
        }
        return result;
    }

    // En cuadrado
    private static int Distance(Vector2Int a, Vector2Int b) => Mathf.Max(Mathf.Abs(a.x - b.x), Mathf.Abs(a.y - b.y));
}
