using UnityEngine;
using Random = Unity.Mathematics.Random;

// Owns the seed and the floor of the run, and creates the generator of every draw that depends on it
public class RunManager : MonoBehaviour
{
    [Tooltip("Floors of a run. The last one leads to the final scene.")]
    [SerializeField, Min(1)] private int floorCount = 3;

    [Header("Testing")]
    [Tooltip("Every new run uses the testing seed instead of a random one.")]
    [SerializeField] private bool useTestingSeed;
    [SerializeField] private uint testingSeed = 1;

    public uint Seed { get; private set; }
    public int Floor { get; private set; }
    public bool IsLastFloor => Floor >= floorCount;
    // Seconds played in the run, without the time in the pause menu
    public float PlayTime { get; private set; }

    // The object that opened the current selection scene
    private RandomStream selectionStream;
    private Vector3 selectionPosition;

    public void StartNewRun()
    {
        Seed = useTestingSeed ? testingSeed : (uint)UnityEngine.Random.Range(int.MinValue, int.MaxValue);
        Floor = 1;
        PlayTime = 0f;
        Debug.Log($"New run with seed {Seed}");
    }

    // The player adds it, so it only counts while there is one in a level
    public void AddPlayTime(float seconds)
    {
        PlayTime += seconds;
    }

    public void AdvanceFloor()
    {
        Floor++;
    }

    // The position identifies the object inside its floor, so the order in which the player visits them doesn't matter
    public Random CreateRandom(RandomStream stream, Vector3 position, int roll = 0)
    {
        return SeededRandom.Create(Seed, stream, Floor, Vector2Int.FloorToInt(position), roll);
    }

    public void BeginSelection(RandomStream stream, Vector3 position)
    {
        selectionStream = stream;
        selectionPosition = position;
    }

    public Random CreateSelectionRandom(int roll = 0)
    {
        return CreateRandom(selectionStream, selectionPosition, roll);
    }
}
