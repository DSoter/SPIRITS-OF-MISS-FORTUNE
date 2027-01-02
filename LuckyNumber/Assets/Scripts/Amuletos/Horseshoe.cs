using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Every few turns it marks a horseshoe in front of the player, and on the next turn it hits the enemies that are there
public class Horseshoe : Amulet
{
    private readonly HorseshoeData horseshoeData;
    private int turn;
    private List<BaseDamageAbility.TileAffected> markedTiles = new();    // Empty while there isn't an attack on its way

    private bool IsPrepared => markedTiles.Count > 0;
    private int TurnsLeft => IsPrepared ? 0 : horseshoeData.Turns - turn % horseshoeData.Turns;

    public override int Counter => TurnsLeft;
    public override string Info => $"Every {horseshoeData.Turns} turns, strike the enemies in front of you for {horseshoeData.Attack.baseDamage * Stacks} damage. \n" +
        (IsPrepared ? "It strikes this turn!" : $"{TurnsLeft} turns left.");

    public Horseshoe(HorseshoeData data) : base(data)
    {
        horseshoeData = data;
    }

    // Before the enemies, so they can't leave the marked tiles
    public override IEnumerator OnPlayerActed()
    {
        if (!IsPrepared) { yield break; }

        AudioManager.Instance.PlaySound("player_attack");

        float duration = horseshoeData.Attack.attackDuration;
        Transform parent = new GameObject("HorseshoeStrike").transform;    // The hitboxes destroy it when they finish
        foreach (BaseDamageAbility.TileAffected tile in markedTiles)
        {
            Vector3 position = new Vector3(tile.coordX, tile.coordY, 0);
            AttackHitbox hitbox = Object.Instantiate(horseshoeData.Attack.attackHitbox, position, Quaternion.identity, parent).GetComponent<AttackHitbox>();
            hitbox.Damage = tile.damagePoint;
            hitbox.LifeDuration = duration;
        }
        markedTiles.Clear();

        yield return new WaitForSeconds(duration);
    }

    public override void OnTurnEnded(MovingPlayer player)
    {
        turn++;
        if (turn % horseshoeData.Turns == 0)
        {
            markedTiles = PlaceTiles(horseshoeData.Attack.tilesAffected, player.transform.position, player.AttackDirection, Stacks);
            foreach (BaseDamageAbility.TileAffected tile in markedTiles)
            {
                GameManager.Instance.previewManager.RegisterTile(tile, PreviewManager.TypeTile.PlayerAttack);
            }
        }
        UpdateInfo();
    }

    public override void CancelPrepared()
    {
        markedTiles.Clear();
        UpdateInfo();
    }

    public override void Hurry()
    {
        if (IsPrepared) { return; }

        turn = horseshoeData.Turns - 1;
        UpdateInfo();
    }

    // Same axes as the attacks of the player: X goes forward and Y to the side
    public static List<BaseDamageAbility.TileAffected> PlaceTiles(IEnumerable<BaseDamageAbility.TileAffected> tiles, Vector3 position, Vector3 direction, int stacks)
    {
        return tiles.Select(tile => new BaseDamageAbility.TileAffected
        {
            coordX = position.x + tile.coordX * direction.x - tile.coordY * direction.y,
            coordY = position.y + tile.coordX * direction.y - tile.coordY * direction.x,
            damagePoint = tile.damagePoint * stacks
        }).ToList();
    }
}
