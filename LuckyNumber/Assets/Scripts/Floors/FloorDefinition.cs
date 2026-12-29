using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

// Rooms that a floor can have and how many of each type. The enemies are chosen in the rooms
[CreateAssetMenu(fileName = "Floor", menuName = "Floors/Floor Definition")]
public class FloorDefinition : ScriptableObject
{
    // Every floor has at least these rooms
    public const int MinChests = 2;
    public const int MinAltars = 2;
    public const int MinShops = 1;

    [Header("Salas")]
    [Tooltip("Salas que pueden salir en esta planta. Las que tengan errores no se usan.")]
    [SerializeField] private RoomTemplate[] rooms = { };

    [Header("Cantidad de salas (mínimo y máximo)")]
    [SerializeField] private Vector2Int combatRooms = new(5, 7);
    [SerializeField] private Vector2Int chestRooms = new(MinChests, MinChests);
    [SerializeField] private Vector2Int altarRooms = new(MinAltars, MinAltars);
    [SerializeField] private Vector2Int shopRooms = new(MinShops, MinShops);

    [Header("Pasillos")]
    [SerializeField] private Vector2Int corridorLength = new(2, 6);
    [SerializeField] private TileBase corridorWall;

    public Vector2Int CombatRooms => combatRooms;
    public Vector2Int ChestRooms => chestRooms;
    public Vector2Int AltarRooms => altarRooms;
    public Vector2Int ShopRooms => shopRooms;
    public Vector2Int CorridorLength => corridorLength;
    public TileBase CorridorWall => corridorWall;

    public IEnumerable<RoomTemplate> GetRooms(RoomType type)
    {
        return rooms.Where(room => room != null && room.IsValid && room.Type == type);
    }

    private void OnValidate()
    {
        combatRooms = ClampRange(combatRooms, 1);
        chestRooms = ClampRange(chestRooms, MinChests);
        altarRooms = ClampRange(altarRooms, MinAltars);
        shopRooms = ClampRange(shopRooms, MinShops);
        corridorLength = ClampRange(corridorLength, 1);
    }

    private static Vector2Int ClampRange(Vector2Int range, int min)
    {
        int start = Mathf.Max(range.x, min);
        return new Vector2Int(start, Mathf.Max(range.y, start));
    }
}
