using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Marca casillas lejos del jugador y en el turno siguiente aparece un cuervo en cada una
public class ScarecrowCurse : Curse
{
    private readonly ScarecrowCurseData data;
    private List<Vector2Int> targets = new List<Vector2Int>();
    private readonly List<SpriteRenderer> previews = new List<SpriteRenderer>();

    private static readonly Color Purple = new Color(0.984f, 0f, 0.969f, 1f);    // El de las casillas de maldición

    protected override string Warning => "The crows come for you";

    public ScarecrowCurse(ScarecrowCurseData data) : base(data)
    {
        this.data = data;
    }

    // El aviso son los propios cuervos en morado
    protected override bool Prepare(CurseManager manager)
    {
        targets = CursePatterns.Around(manager.PlayerCell, data.Radius, data.Crows, manager.FreeCells(), count => Random.Range(0, count));

        Sprite crow = data.CrowPrefab.GetComponentInChildren<SpriteRenderer>().sprite;
        foreach (Vector2Int cell in targets)
        {
            previews.Add(manager.ShowSprite(crow, CurseManager.CellCenter(cell), Purple));
        }
        return targets.Count > 0;
    }

    // Si alguien se ha puesto encima de la casilla, ese cuervo no aparece
    protected override IEnumerator Strike(CurseManager manager)
    {
        HidePreviews();
        foreach (Vector2Int cell in targets)
        {
            if (manager.IsFree(cell)) { manager.Summon(data.CrowPrefab, cell); }
        }
        Physics2D.SyncTransforms();
        yield break;
    }

    public override void CancelPrepared()
    {
        HidePreviews();
        base.CancelPrepared();
    }

    public override void Unequip()
    {
        HidePreviews();
        base.Unequip();
    }

    private void HidePreviews()
    {
        foreach (SpriteRenderer preview in previews)
        {
            if (preview != null) { Object.Destroy(preview.gameObject); }    // Al cambiar de escena ya no existen
        }
        previews.Clear();
    }
}
