using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Marca la línea que el jugador tiene delante y en el turno siguiente la cruza un gato negro.
// Araña a todo el que esté en ella, y al jugador además le roba karma
public class BlackCatCurse : Curse
{
    private readonly BlackCatCurseData data;
    private List<Vector2Int> line = new List<Vector2Int>();

    protected override string Warning => "A black cat crosses your path";

    public BlackCatCurse(BlackCatCurseData data) : base(data)
    {
        this.data = data;
    }

    protected override bool Prepare(CurseManager manager)
    {
        line = CursePatterns.CrossingLine(manager.PlayerCell, manager.PlayerDirection, data.Reach, manager.IsWall);
        manager.ShowPreview(line, data.Damage);
        return line.Count > 0;
    }

    protected override IEnumerator Strike(CurseManager manager)
    {
        // Unas veces va en un sentido y otras en el otro
        if (Random.Range(0, 2) == 0) { line.Reverse(); }
        yield return manager.MoveSprite(data.Icon, CurseManager.CellCenter(line[0]), CurseManager.CellCenter(line[line.Count - 1]));

        if (line.Contains(manager.PlayerCell)) { manager.StealKarma(data.StolenKarma); }
        yield return manager.Hit(line, data.Damage);
    }
}
