using System.Collections;
using UnityEngine;

// Marca la casilla del jugador y en el turno siguiente cae un piano, que aplasta a quien haya allí
public class PianoCurse : Curse
{
    private readonly PianoCurseData data;
    private Vector2Int target;

    protected override string Warning => "A piano falls on you";

    public PianoCurse(PianoCurseData data) : base(data)
    {
        this.data = data;
    }

    protected override bool Prepare(CurseManager manager)
    {
        target = manager.PlayerCell;
        manager.ShowPreview(new[] { target }, data.Damage);
        return true;
    }

    protected override IEnumerator Strike(CurseManager manager)
    {
        Vector3 ground = CurseManager.CellCenter(target);
        yield return manager.MoveSprite(data.Icon, ground + Vector3.up * 6f, ground);
        yield return manager.Hit(new[] { target }, data.Damage);
    }
}
