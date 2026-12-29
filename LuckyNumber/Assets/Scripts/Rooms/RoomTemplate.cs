using System.Collections.Generic;
using UnityEngine;

// Hand-made room that the generator can place in a floor. Its shape is worked out from its tiles when the prefab is saved
public class RoomTemplate : MonoBehaviour
{
    [SerializeField] private RoomType type = RoomType.Combat;

    [SerializeField, HideInInspector] private List<Vector2Int> footprint = new();
    [SerializeField, HideInInspector] private List<Vector2Int> interior = new();
    [SerializeField, HideInInspector] private List<string> errors = new();

    public RoomType Type => type;
    public IReadOnlyList<Vector2Int> Footprint => footprint;    // Every tile that no other room can use
    public IReadOnlyList<Vector2Int> Interior => interior;      // Floor that the player can walk on
    public IReadOnlyList<string> Errors => errors;
    public bool IsValid => interior.Count > 0 && errors.Count == 0;

    public RoomDoor[] Doors => GetComponentsInChildren<RoomDoor>();
    public RoomMarker[] Markers => GetComponentsInChildren<RoomMarker>();

    public void Initialize(RoomType roomType)
    {
        type = roomType;
    }

    public void SetShape(IEnumerable<Vector2Int> footprintCells, IEnumerable<Vector2Int> interiorCells, IEnumerable<string> foundErrors)
    {
        footprint = new List<Vector2Int>(footprintCells);
        interior = new List<Vector2Int>(interiorCells);
        errors = new List<string>(foundErrors);
    }

    public Vector2Int GetCell(Component element)
    {
        return Vector2Int.FloorToInt(transform.InverseTransformPoint(element.transform.position));
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = IsValid ? new Color(0, 1, 0, 0.15f) : new Color(1, 0, 0, 0.15f);

        foreach (Vector2Int cell in interior)
        {
            Gizmos.DrawCube(new Vector3(cell.x + 0.5f, cell.y + 0.5f), Vector3.one);
        }
    }
}
