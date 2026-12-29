using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

// Checks the rules of the floors with every definition of the project and many seeds
public class FloorLayoutGeneratorTests
{
    private const int Seeds = 1000;

    private static IEnumerable<string> Definitions =>
        AssetDatabase.FindAssets("t:FloorDefinition").Select(AssetDatabase.GUIDToAssetPath);

    private static FloorLayout Generate(FloorDefinition definition, uint seed)
    {
        return new FloorLayoutGenerator(definition)
            .Generate(attempt => SeededRandom.Create(seed, RandomStream.Layout, 0, Vector2Int.zero, attempt));
    }

    [TestCaseSource(nameof(Definitions))]
    public void EveryFloor_FollowsTheRules(string path)
    {
        FloorDefinition definition = AssetDatabase.LoadAssetAtPath<FloorDefinition>(path);

        for (uint seed = 1; seed <= Seeds; seed++)
        {
            FloorLayout layout = Generate(definition, seed);

            CheckRoomCounts(layout, seed);
            CheckNothingOverlaps(layout, seed);
            CheckExitIsOnlyBehindBoss(layout, seed);
            CheckBossIsFarthest(layout, seed);
        }
    }

    [TestCaseSource(nameof(Definitions))]
    public void SameSeed_GivesTheSameFloor(string path)
    {
        FloorDefinition definition = AssetDatabase.LoadAssetAtPath<FloorDefinition>(path);

        Assert.AreEqual(Describe(Generate(definition, 12345)), Describe(Generate(definition, 12345)));
        Assert.AreNotEqual(Describe(Generate(definition, 12345)), Describe(Generate(definition, 999)));
    }

    private static void CheckRoomCounts(FloorLayout layout, uint seed)
    {
        int Count(RoomType type) => layout.Rooms.Count(room => room.Type == type);

        Assert.AreEqual(1, Count(RoomType.Start), $"Start, seed {seed}");
        Assert.AreEqual(1, Count(RoomType.Boss), $"Boss, seed {seed}");
        Assert.AreEqual(1, Count(RoomType.Exit), $"Exit, seed {seed}");
        Assert.GreaterOrEqual(Count(RoomType.Chest), FloorDefinition.MinChests, $"Chest, seed {seed}");
        Assert.GreaterOrEqual(Count(RoomType.Altar), FloorDefinition.MinAltars, $"Altar, seed {seed}");
        Assert.GreaterOrEqual(Count(RoomType.Shop), FloorDefinition.MinShops, $"Shop, seed {seed}");
    }

    private static void CheckNothingOverlaps(FloorLayout layout, uint seed)
    {
        HashSet<Vector2Int> used = new();
        IEnumerable<Vector2Int> cells = layout.Rooms.SelectMany(room => room.Footprint)
            .Concat(layout.Corridors.SelectMany(corridor => corridor.Footprint));

        Assert.IsTrue(cells.All(used.Add), $"Seed {seed}");
    }

    // Closing the entrance of the boss, only the boss and the exit are out of reach.
    // Closing the entrance of the exit, only the exit is
    private static void CheckExitIsOnlyBehindBoss(FloorLayout layout, uint seed)
    {
        PlacedRoom boss = layout.GetRoom(RoomType.Boss);
        PlacedRoom exit = layout.GetRoom(RoomType.Exit);

        CollectionAssert.AreEquivalent(new[] { boss, exit }, GetUnreachableRooms(layout, boss.Entrance), $"Seed {seed}");
        CollectionAssert.AreEquivalent(new[] { exit }, GetUnreachableRooms(layout, exit.Entrance), $"Seed {seed}");
    }

    private static void CheckBossIsFarthest(FloorLayout layout, uint seed)
    {
        Dictionary<Vector2Int, int> steps = layout.GetStepsFromStart();
        PlacedRoom boss = layout.GetRoom(RoomType.Boss);

        foreach (PlacedRoom room in layout.Rooms.Where(room => room.Type is not (RoomType.Boss or RoomType.Exit)))
        {
            Assert.Less(room.Depth, boss.Depth, $"{room.Type}, seed {seed}");
            if (room.Entrance != null) { Assert.Less(steps[room.Entrance.End], steps[boss.Entrance.End], $"{room.Type}, seed {seed}"); }
        }
    }

    // It joins the tiles on its own, without the paths that the layout calculates
    private static List<PlacedRoom> GetUnreachableRooms(FloorLayout layout, Corridor closed)
    {
        HashSet<Vector2Int> pending = new(layout.Rooms.SelectMany(room => room.Interior));
        pending.UnionWith(layout.Corridors.Where(corridor => corridor != closed).SelectMany(corridor => corridor.Floor));

        Stack<Vector2Int> reached = new();
        reached.Push(layout.GetRoom(RoomType.Start).GetMarkerCell(MarkerType.PlayerStart));
        while (reached.Count > 0)
        {
            Vector2Int cell = reached.Pop();
            if (!pending.Remove(cell)) { continue; }

            reached.Push(cell + Vector2Int.up);
            reached.Push(cell + Vector2Int.down);
            reached.Push(cell + Vector2Int.left);
            reached.Push(cell + Vector2Int.right);
        }

        return layout.Rooms.Where(room => room.Interior.Any(pending.Contains)).ToList();
    }

    private static string Describe(FloorLayout layout)
    {
        return string.Join("\n", layout.Rooms.Select(room => $"{room.Template.name} {room.Position} {room.Entrance?.End}"));
    }
}
