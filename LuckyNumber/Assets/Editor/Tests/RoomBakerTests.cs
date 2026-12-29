using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

// Boss room of 13x11 tiles built on a copy of the base prefab, which is never saved
public class RoomBakerTests
{
    private const string BasePrefab = "Assets/Prefabs/Rooms/RoomBase.prefab";
    private static readonly Vector2Int Size = new(13, 11);

    private GameObject root;
    private Tile tile;
    private RoomTemplate room;

    [SetUp]
    public void SetUp()
    {
        root = PrefabUtility.LoadPrefabContents(BasePrefab);
        tile = ScriptableObject.CreateInstance<Tile>();
        room = root.GetComponent<RoomTemplate>();
        room.Initialize(RoomType.Boss);

        Tilemap walls = root.GetComponentsInChildren<Tilemap>().First(tilemap => tilemap.CompareTag("Wall"));
        foreach (Vector2Int cell in new RectInt(Vector2Int.zero, Size).allPositionsWithin)
        {
            bool isBorder = cell.x == 0 || cell.y == 0 || cell.x == Size.x - 1 || cell.y == Size.y - 1;
            if (isBorder) { walls.SetTile((Vector3Int)cell, tile); }
        }
    }

    [TearDown]
    public void TearDown()
    {
        PrefabUtility.UnloadPrefabContents(root);
        Object.DestroyImmediate(tile);
    }

    private T Add<T>(int x, int y) where T : Component
    {
        GameObject element = new(typeof(T).Name);
        element.transform.SetParent(root.transform, false);
        element.transform.localPosition = new Vector3(x + 0.5f, y + 0.5f);

        return element.AddComponent<T>();
    }

    private void AddTwoDoors()
    {
        Add<RoomDoor>(0, 5);
        Add<RoomDoor>(12, 5);
    }

    private bool IsValid()
    {
        RoomBaker.Bake(room);
        return room.IsValid;
    }

    [Test]
    public void BossRoom_WithBossAndTwoDoors_IsValid()
    {
        AddTwoDoors();
        Add<RoomMarker>(6, 5).Initialize(MarkerType.Boss, LoadEnemy("Boss"));

        Assert.IsTrue(IsValid(), string.Join("\n", room.Errors));
    }

    [Test]
    public void BossRoom_WithOneDoor_IsNotValid()
    {
        Add<RoomDoor>(0, 5);
        Add<RoomMarker>(6, 5).Initialize(MarkerType.Boss, LoadEnemy("Boss"));

        Assert.IsFalse(IsValid());
    }

    [Test]
    public void BossRoom_WithoutBoss_IsNotValid()
    {
        AddTwoDoors();

        Assert.IsFalse(IsValid());
    }

    // The boss also takes up the tiles on the right and above, so in the last column it would be inside the wall
    [Test]
    public void BossNextToTheRightWall_DoesNotFit()
    {
        AddTwoDoors();
        Add<RoomMarker>(11, 5).Initialize(MarkerType.Boss, LoadEnemy("Boss"));

        Assert.IsFalse(IsValid());
    }

    [TestCase("Skeleton", "Crow", true)]
    [TestCase("Skeleton", "Skeleton", false)]
    [TestCase("Skeleton", "Boss", false)]
    [TestCase("Skeleton", null, false)]
    public void EnemiesOfAMarker_AreChecked(string first, string second, bool expected)
    {
        AddTwoDoors();
        Add<RoomMarker>(6, 5).Initialize(MarkerType.Boss, LoadEnemy("Boss"));
        Add<RoomMarker>(3, 3).Initialize(MarkerType.Enemies, LoadEnemy(first), LoadEnemy(second));

        Assert.AreEqual(expected, IsValid(), string.Join("\n", room.Errors));
    }

    [Test]
    public void MarkersWithoutEnemies_AreNotValid()
    {
        AddTwoDoors();
        RoomMarker boss = Add<RoomMarker>(6, 5);
        boss.Initialize(MarkerType.Boss);
        Assert.IsFalse(IsValid(), "Boss");

        boss.Initialize(MarkerType.Boss, LoadEnemy("Boss"));
        Add<RoomMarker>(3, 3).Initialize(MarkerType.Enemies);
        Assert.IsFalse(IsValid(), "Enemies");
    }

    [Test]
    public void SmallEnemyInTheMarkerOfTheBoss_IsNotValid()
    {
        AddTwoDoors();
        Add<RoomMarker>(6, 5).Initialize(MarkerType.Boss, LoadEnemy("Skeleton"));

        Assert.IsFalse(IsValid());
    }

    private static Enemy LoadEnemy(string name)
    {
        return name == null ? null : AssetDatabase.LoadAssetAtPath<Enemy>($"Assets/Prefabs/Enemies/{name}.prefab");
    }
}
