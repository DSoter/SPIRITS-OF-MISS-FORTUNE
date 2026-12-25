using System.Collections.Generic;
using UnityEngine;

// Tiles around the player, who looks upwards, with the total damage that a group of attacks deals to each one
public class DamageMap : MonoBehaviour
{
    [SerializeField] private DamageMapTile tilePrefab;

    [Header("Grid")]
    [Tooltip("Tiles shown in every direction from the player, who stays in the center.")]
    [SerializeField, Min(1)] private int range = 3;
    [Tooltip("Distance between the centers of two neighbouring tiles.")]
    [SerializeField, Min(0f)] private float spacing = 31f;

    [Header("Colors")]
    [SerializeField] private Color emptyColor = Color.black;
    [SerializeField] private Color playerColor = Color.white;
    [SerializeField] private Color damageColor = Color.blue;
    [SerializeField] private Color damageTextColor = Color.white;
    [SerializeField] private Color previewColor = Color.yellow;
    [SerializeField] private Color previewTextColor = Color.black;

    private readonly Dictionary<Vector2Int, DamageMapTile> tiles = new();
    private readonly Dictionary<Vector2Int, int> damages = new();
    private readonly HashSet<Vector2Int> previewedTiles = new();

    private void Awake()
    {
        for (int y = -range; y <= range; y++)
        {
            for (int x = -range; x <= range; x++)
            {
                DamageMapTile tile = Instantiate(tilePrefab, transform);
                ((RectTransform)tile.transform).anchoredPosition = new Vector2(x, y) * spacing;
                tiles.Add(new Vector2Int(x, y), tile);
            }
        }
    }

    // The tiles that the previewed attack reaches are highlighted. Their damage already includes it
    public void Show(IEnumerable<DamageAbility> attacks, BaseDamageAbility previewedAttack = null)
    {
        damages.Clear();
        previewedTiles.Clear();

        foreach (DamageAbility attack in attacks)
            AddDamage(attack.tilesAffected);

        if (previewedAttack != null)
        {
            AddDamage(previewedAttack.tilesAffected);

            foreach (BaseDamageAbility.TileAffected tile in previewedAttack.tilesAffected)
                previewedTiles.Add(GetMapPosition(tile));
        }

        foreach (var (position, tile) in tiles)
            ShowTile(tile, position);
    }

    private void AddDamage(IEnumerable<BaseDamageAbility.TileAffected> affectedTiles)
    {
        foreach (BaseDamageAbility.TileAffected tile in affectedTiles)
        {
            Vector2Int position = GetMapPosition(tile);

            if (!tiles.ContainsKey(position))
                Debug.LogWarning($"The damage map is too small to show the tile {position}", this);

            damages[position] = damages.GetValueOrDefault(position) + tile.damagePoint;
        }
    }

    private void ShowTile(DamageMapTile tile, Vector2Int position)
    {
        if (damages.TryGetValue(position, out int damage))
        {
            bool isPreviewed = previewedTiles.Contains(position);
            tile.Show(isPreviewed ? previewColor : damageColor, damage, isPreviewed ? previewTextColor : damageTextColor);
        }
        else
        {
            tile.Show(position == Vector2Int.zero ? playerColor : emptyColor);
        }
    }

    // Position relative to the player. In the attacks, X is the distance in front of the player and Y the distance to the side
    private Vector2Int GetMapPosition(BaseDamageAbility.TileAffected tile)
    {
        return new Vector2Int(-Mathf.RoundToInt(tile.coordY), Mathf.RoundToInt(tile.coordX));
    }
}