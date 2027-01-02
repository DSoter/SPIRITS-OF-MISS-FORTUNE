using System.Collections.Generic;
using UnityEngine;

// Casillas de los ataques. Sin estado, para poder probarlas con tests
public static class AttackPatterns
{
    // Anillo a esa distancia del cuadrado size x size cuya casilla inferior izquierda es anchor
    public static IEnumerable<Vector2Int> Ring(Vector2Int anchor, int size, int distance)
    {
        int max = size - 1 + distance;
        for (int x = -distance; x <= max; x++)
        {
            for (int y = -distance; y <= max; y++)
            {
                if (x == -distance || x == max || y == -distance || y == max) { yield return anchor + new Vector2Int(x, y); }
            }
        }
    }

    // Franja delante del cuerpo, igual de ancha que él
    public static IEnumerable<Vector2Int> Slam(Vector2Int anchor, int size, Vector2Int direction, int length)
    {
        for (int forward = 1; forward <= length; forward++)
        {
            for (int side = 0; side < size; side++)
            {
                if (direction.x > 0) { yield return anchor + new Vector2Int(size - 1 + forward, side); }
                else if (direction.x < 0) { yield return anchor + new Vector2Int(-forward, side); }
                else if (direction.y > 0) { yield return anchor + new Vector2Int(side, size - 1 + forward); }
                else { yield return anchor + new Vector2Int(side, -forward); }
            }
        }
    }

    // Las casillas de un cuadrado que tienen el mismo color de ajedrez que colorOf
    public static IEnumerable<Vector2Int> Checker(Vector2Int center, int radius, Vector2Int colorOf)
    {
        for (int x = -radius; x <= radius; x++)
        {
            for (int y = -radius; y <= radius; y++)
            {
                Vector2Int cell = center + new Vector2Int(x, y);
                if (((cell.x + cell.y - colorOf.x - colorOf.y) & 1) == 0) { yield return cell; }
            }
        }
    }

    // Casillas a las que se llega desde start sin cruzar muros, a range pasos como mucho.
    // Sirve para no salirse de la sala: al otro lado de sus muros no hay más muros
    public static HashSet<Vector2Int> Reachable(Vector2Int start, int range, System.Func<Vector2Int, bool> isWall)
    {
        HashSet<Vector2Int> reached = new HashSet<Vector2Int> { start };
        List<Vector2Int> border = new List<Vector2Int> { start };
        Vector2Int[] steps = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

        for (int i = 0; i < range; i++)
        {
            List<Vector2Int> next = new List<Vector2Int>();
            foreach (Vector2Int cell in border)
            {
                foreach (Vector2Int step in steps)
                {
                    Vector2Int neighbour = cell + step;
                    if (!isWall(neighbour) && reached.Add(neighbour)) { next.Add(neighbour); }
                }
            }
            border = next;
        }
        return reached;
    }

    // Aspa: el centro y las cuatro diagonales. Cualquier paso la esquiva
    public static IEnumerable<Vector2Int> Diagonals(Vector2Int center, int length)
    {
        yield return center;
        for (int i = 1; i <= length; i++)
        {
            yield return center + new Vector2Int(i, i);
            yield return center + new Vector2Int(-i, i);
            yield return center + new Vector2Int(i, -i);
            yield return center + new Vector2Int(-i, -i);
        }
    }

    // El centro y las casillas a dos pasos. Cualquier paso lo esquiva
    public static IEnumerable<Vector2Int> Diamond(Vector2Int center)
    {
        yield return center;
        for (int x = -2; x <= 2; x++)
        {
            int y = 2 - Mathf.Abs(x);
            yield return center + new Vector2Int(x, y);
            if (y != 0) { yield return center + new Vector2Int(x, -y); }
        }
    }
}
