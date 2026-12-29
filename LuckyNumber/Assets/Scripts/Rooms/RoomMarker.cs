using UnityEngine;

public enum MarkerType
{
    PlayerStart = 0,
    Enemies = 1,
    Chest = 2,
    Altar = 3,
    Shop = 4,
    Stairs = 5,
    Boss = 6
}

// Place of a room where the generator will put something
public class RoomMarker : MonoBehaviour
{
    private const int BossSize = 2;

    [SerializeField] private MarkerType type;

    [Tooltip("Solo para enemigos: casillas alrededor del marcador en las que pueden aparecer.")]
    [SerializeField, Min(0)] private int range = 1;

    public MarkerType Type => type;
    public int Range => range;

    // Side of the square of tiles that it takes up, with the marker in the bottom left one
    public int Size => type == MarkerType.Boss ? BossSize : 1;

    public void Initialize(MarkerType markerType)
    {
        type = markerType;
    }

    private void OnDrawGizmos()
    {
        int size = type == MarkerType.Enemies ? range * 2 + 1 : Size;
        Vector3 center = transform.position + new Vector3(Size - 1, Size - 1) * 0.5f;

        Gizmos.color = GetColor();
        Gizmos.DrawWireCube(center, new Vector3(size, size));
        Gizmos.DrawSphere(transform.position, 0.2f);

#if UNITY_EDITOR
        UnityEditor.Handles.Label(transform.position + Vector3.up * 0.8f, type.ToString());
#endif
    }

    private Color GetColor()
    {
        return type switch
        {
            MarkerType.PlayerStart => Color.cyan,
            MarkerType.Enemies => Color.red,
            MarkerType.Stairs => Color.white,
            MarkerType.Boss => new Color(1f, 0.5f, 0f),    // Magenta is for the doors that don't fit
            _ => Color.yellow
        };
    }
}
