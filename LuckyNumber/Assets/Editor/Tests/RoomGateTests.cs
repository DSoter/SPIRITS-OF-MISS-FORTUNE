using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

public class RoomGateTests
{
    private static readonly Vector3Int DoorCell = new(4, 2);

    private GameObject root;
    private Tilemap walls;
    private Tile wall;
    private RoomGate gate;

    [SetUp]
    public void SetUp()
    {
        root = new GameObject("Grid", typeof(Grid));
        walls = new GameObject("Walls", typeof(Tilemap)).GetComponent<Tilemap>();
        walls.transform.SetParent(root.transform);

        wall = ScriptableObject.CreateInstance<Tile>();
        walls.SetTile(DoorCell, wall);

        gate = root.AddComponent<RoomGate>();
        gate.Add(walls, DoorCell);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(root);
        Object.DestroyImmediate(wall);
    }

    [Test]
    public void ClosingTheGate_PutsTheSameWallBack()
    {
        gate.Open();
        Assert.IsFalse(walls.HasTile(DoorCell));

        gate.Close();
        Assert.AreEqual(wall, walls.GetTile(DoorCell));
    }

    [TestCase("Skeleton", 4.5f, 2.5f, true)]
    [TestCase("Skeleton", 5.5f, 2.5f, false)]
    [TestCase("Boss", 5f, 3f, true)]
    [TestCase("Boss", 6f, 3f, false)]
    public void EnemyInTheDoor_IsDetected(string enemyName, float x, float y, bool expected)
    {
        Enemy prefab = AssetDatabase.LoadAssetAtPath<Enemy>($"Assets/Prefabs/Enemies/{enemyName}.prefab");
        Enemy enemy = Object.Instantiate(prefab, new Vector3(x, y), Quaternion.identity, root.transform);

        Assert.AreEqual(expected, gate.Overlaps(enemy));
    }
}
