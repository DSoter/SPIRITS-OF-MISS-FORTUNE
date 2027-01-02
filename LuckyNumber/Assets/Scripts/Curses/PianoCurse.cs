using System.Collections;
using DG.Tweening;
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
        SpriteRenderer piano = manager.ShowSprite(data.Sprite, ground + Vector3.up * 6f, Color.white);

        piano.transform.DOMove(ground, data.FallSeconds).SetEase(Ease.InQuad);    // Cada vez más rápido
        yield return new WaitForSeconds(data.FallSeconds);

        // El daño llega al tocar el suelo, y el piano se queda ahí un momento
        AudioManager.Instance.PlaySound("enemy_attack");
        manager.Hit(target, data.Damage);
        yield return manager.WaitForHits();
        yield return new WaitForSeconds(data.RestSeconds);

        if (piano != null)
        {
            piano.transform.DOKill();
            Object.Destroy(piano.gameObject);
        }
    }
}
