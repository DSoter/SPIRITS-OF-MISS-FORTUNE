using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Un ataque tal y como lo enseña el glosario: quien lo lanza mira hacia arriba
public class GlossaryAttack
{
    public string Name { get; }
    // La casilla (0, 0) es la inferior izquierda del que ataca
    public IReadOnlyList<(Vector2Int cell, int damage)> Cells { get; }
    // Los que caen alrededor del jugador se dibujan con él en (0, 0), sin el que ataca
    public bool CenteredOnPlayer { get; }

    public GlossaryAttack(string name, IEnumerable<(Vector2Int, int)> cells, bool centeredOnPlayer = false)
    {
        Name = name;
        Cells = cells.ToList();
        CenteredOnPlayer = centeredOnPlayer;
    }

    public GlossaryAttack(string name, IEnumerable<Vector2Int> cells, int damage, bool centeredOnPlayer = false)
        : this(name, cells.Select(cell => (cell, damage)), centeredOnPlayer) { }

    // En los assets, X es la distancia hacia delante e Y hacia un lado, medidas desde el centro del que ataca
    public static GlossaryAttack FromTiles(string name, IEnumerable<BaseDamageAbility.TileAffected> tiles, int size = 1)
    {
        float center = (size - 1) * 0.5f;
        return new GlossaryAttack(name, tiles.Select(tile =>
            (new Vector2Int(Mathf.RoundToInt(center - tile.coordY), Mathf.RoundToInt(center + tile.coordX)), tile.damagePoint)));
    }
}
