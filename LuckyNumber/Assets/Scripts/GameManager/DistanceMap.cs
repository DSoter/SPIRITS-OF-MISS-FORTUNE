using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Distancias (en pasos) hasta el jugador, calculadas con BFS.
/// Hay un mapa por cada combinación de tamaño y de atravesar muros o no.
/// La posición de un enemigo es su casilla inferior izquierda (ancla).
/// Distancia 1 = el enemigo está tocando al jugador.
/// </summary>
public class DistanceMap
{
    public const int Unreachable = int.MaxValue;

    // Movimiento en 4 direcciones.
    private static readonly Vector2Int[] Directions =
    {
        Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right
    };

    private readonly int halfWidth;
    private readonly int halfHeight;
    private readonly Func<Vector2Int, bool> isWall;
    private readonly Func<Vector2Int, bool> isObstacle;
    private readonly Dictionary<(int size, bool passWalls), int[,]> maps =
        new Dictionary<(int size, bool passWalls), int[,]>();
    private Vector2Int player;

    /// <param name="halfWidth">Casillas que abarca el mapa a izquierda y derecha del jugador.</param>
    /// <param name="halfHeight">Casillas que abarca el mapa arriba y abajo del jugador.</param>
    /// <param name="isWall">Devuelve true si la casilla es un muro.</param>
    /// <param name="isObstacle">Devuelve true si ningún enemigo puede pisar la casilla.</param>
    public DistanceMap(int halfWidth, int halfHeight, Func<Vector2Int, bool> isWall,
                       Func<Vector2Int, bool> isObstacle)
    {
        this.halfWidth = halfWidth;
        this.halfHeight = halfHeight;
        this.isWall = isWall;
        this.isObstacle = isObstacle;
    }

    /// <summary>Llamar cada vez que el jugador cambie de casilla o cambien los muros.</summary>
    public void Recalculate(Vector2Int playerCell)
    {
        player = playerCell;
        maps.Clear(); // Cada mapa se vuelve a calcular cuando alguien lo pida
    }

    /// <summary>True si alguna de las casillas del enemigo está dentro del mapa.</summary>
    public bool Contains(Vector2Int anchor, int size)
    {
        return Bounds(size).Contains(anchor);
    }

    // Anclas cuyo enemigo pisa el rectángulo: los grandes empiezan antes por la izquierda y por abajo
    private RectInt Bounds(int size)
    {
        return new RectInt(player.x - halfWidth - (size - 1), player.y - halfHeight - (size - 1),
                           halfWidth * 2 + size, halfHeight * 2 + size);
    }

    public int GetDistance(Vector2Int anchor, int size, bool canPassWalls)
    {
        RectInt bounds = Bounds(size);
        if (!bounds.Contains(anchor)) return Unreachable;

        if (!maps.TryGetValue((size, canPassWalls), out int[,] map))
        {
            map = Build(size, canPassWalls);
            maps.Add((size, canPassWalls), map);
        }
        return map[anchor.x - bounds.xMin, anchor.y - bounds.yMin];
    }

    /// <summary>
    /// Elige el siguiente paso contando a los demás enemigos como muros. Si así no hay camino, o es
    /// más de maxDetour pasos más largo que sin ellos, solo avanza por el camino corto si está libre.
    /// </summary>
    /// <param name="isOccupied">True si en esa posición chocaría con otro enemigo.</param>
    public bool TryGetNextStep(Vector2Int from, int size, bool canPassWalls, int maxDetour,
                               Func<Vector2Int, bool> isOccupied, out Vector2Int next)
    {
        next = from;

        int shortest = GetDistance(from, size, canPassWalls);
        if (shortest <= 1) return false; // Ya está tocando al jugador

        // Mapa con los enemigos como muros: cambia según quién se haya movido ya
        int[,] blocked = Build(size, canPassWalls, isOccupied);
        RectInt bounds = Bounds(size);
        int Around(Vector2Int a) =>
            bounds.Contains(a) ? blocked[a.x - bounds.xMin, a.y - bounds.yMin] : Unreachable;

        int current = Around(from);
        bool goAround = current != Unreachable &&
                        (shortest == Unreachable || current - shortest <= maxDetour);

        int best = goAround ? current : shortest;
        foreach (Vector2Int direction in Directions)
        {
            Vector2Int candidate = from + direction;
            int distance = goAround ? Around(candidate) : GetDistance(candidate, size, canPassWalls);

            if (distance >= best || isOccupied(candidate)) continue;

            best = distance;
            next = candidate;
        }

        return next != from;
    }

    private int[,] Build(int size, bool canPassWalls, Func<Vector2Int, bool> isOccupied = null)
    {
        RectInt bounds = Bounds(size);
        int[,] map = new int[bounds.width, bounds.height];
        for (int x = 0; x < bounds.width; x++)
            for (int y = 0; y < bounds.height; y++)
                map[x, y] = Unreachable;

        var queue = new Queue<Vector2Int>();

        // Puntos de partida: las posiciones desde las que se toca al jugador por un lado
        for (int i = 0; i < size; i++)
        {
            TryAdd(player + new Vector2Int(-size, -i), 1);
            TryAdd(player + new Vector2Int(1, -i), 1);
            TryAdd(player + new Vector2Int(-i, -size), 1);
            TryAdd(player + new Vector2Int(-i, 1), 1);
        }

        while (queue.Count > 0)
        {
            Vector2Int current = queue.Dequeue();
            int nextDistance = map[current.x - bounds.xMin, current.y - bounds.yMin] + 1;

            foreach (Vector2Int direction in Directions)
                TryAdd(current + direction, nextDistance);
        }

        return map;

        void TryAdd(Vector2Int anchor, int distance)
        {
            if (!bounds.Contains(anchor)) return;

            int x = anchor.x - bounds.xMin;
            int y = anchor.y - bounds.yMin;
            if (map[x, y] != Unreachable || !Fits(anchor, size, canPassWalls)) return;
            if (isOccupied != null && isOccupied(anchor)) return;

            map[x, y] = distance;
            queue.Enqueue(anchor);
        }
    }

    // Todas las casillas que ocuparía deben estar libres de muros, objetos y del jugador
    private bool Fits(Vector2Int anchor, int size, bool canPassWalls)
    {
        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                Vector2Int cell = anchor + new Vector2Int(x, y);
                if (cell == player || isObstacle(cell)) return false;
                if (!canPassWalls && isWall(cell)) return false;
            }
        }
        return true;
    }
}
