using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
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
        Vector3 start = CurseManager.CellCenter(line[0]);
        Vector3 end = CurseManager.CellCenter(line[line.Count - 1]);
        Vector2Int playerCell = manager.PlayerCell;

        SpriteRenderer cat = manager.ShowSprite(data.Sprite, start, Color.white);
        cat.flipX = end.x < start.x;
        cat.transform.DOMove(end, data.SecondsPerTile * line.Count).SetEase(Ease.Linear);
        AudioManager.Instance.PlaySound("enemy_attack");

        // Araña cada casilla al pasar por ella
        foreach (Vector2Int cell in line)
        {
            manager.Hit(cell, data.Damage);
            if (cell == playerCell) { manager.StealKarma(data.StolenKarma); }
            yield return new WaitForSeconds(data.SecondsPerTile);
        }

        if (cat != null)
        {
            cat.transform.DOKill();
            Object.Destroy(cat.gameObject);
        }
        yield return manager.WaitForHits();
    }
}
