using UnityEngine;

// Possible opening in the wall of a room. The wall is painted closed, and the generator opens only the doors that it uses
public class RoomDoor : MonoBehaviour
{
    public const int Width = 3;
    public const int WidthWithJambs = Width + 2;    // One wall tile on each side, where the corridor walls join

    // Points out of the room. It is worked out when the room is validated
    [SerializeField, HideInInspector] private Vector2Int direction;

    public Vector2Int Direction
    {
        get { return direction; }
        set { direction = value; }
    }

    private void OnDrawGizmos()
    {
        bool isPlaced = direction != Vector2Int.zero;
        Vector3 outwards = new(direction.x, direction.y);
        Vector3 size = direction.x != 0 ? new Vector3(1, Width) : new Vector3(Width, 1);

        Gizmos.color = isPlaced ? Color.green : Color.magenta;
        Gizmos.DrawWireCube(transform.position, size);
        Gizmos.DrawLine(transform.position, transform.position + outwards * 2);
    }
}
