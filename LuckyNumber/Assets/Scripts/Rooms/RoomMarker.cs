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
    [SerializeField] private MarkerType type;

    [Tooltip("Solo para enemigos: casillas alrededor del marcador en las que pueden aparecer.")]
    [SerializeField, Min(0)] private int range = 1;

    public MarkerType Type => type;
    public int Range => range;

    public void Initialize(MarkerType markerType)
    {
        type = markerType;
    }

    private void OnDrawGizmos()
    {
        int size = type == MarkerType.Enemies ? range * 2 + 1 : 1;

        Gizmos.color = GetColor();
        Gizmos.DrawWireCube(transform.position, new Vector3(size, size));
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
            MarkerType.Boss => Color.magenta,
            _ => Color.yellow
        };
    }
}
