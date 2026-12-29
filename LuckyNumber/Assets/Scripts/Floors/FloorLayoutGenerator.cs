using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = Unity.Mathematics.Random;

// Decides the rooms of a floor and where they go. The path to the boss is placed first, and the other rooms branch off it.
// The boss is the farthest room from the start, and the exit is the only room after it
public class FloorLayoutGenerator
{
    private const int MaxAttempts = 200;
    private const float MainPathShare = 0.6f;    // Combat rooms that are on the path to the boss

    private readonly FloorDefinition definition;
    private Random random;
    private FloorLayout layout;

    public int Attempts { get; private set; }

    public FloorLayoutGenerator(FloorDefinition definition)
    {
        this.definition = definition;
    }

    // Each attempt has its own random generator, received from its number
    public FloorLayout Generate(Func<int, Random> createRandom)
    {
        for (Attempts = 1; Attempts <= MaxAttempts; Attempts++)
        {
            random = createRandom(Attempts);
            layout = new FloorLayout();

            if (TryPlaceRooms() && IsBossFarthest()) { return layout; }
        }

        throw new InvalidOperationException($"No se ha podido generar la planta {definition.name} en {MaxAttempts} intentos. "
            + "Revisa que tenga salas válidas de todos los tipos y con bastantes puertas.");
    }

    private bool TryPlaceRooms()
    {
        RoomTemplate startTemplate = GetTemplates(RoomType.Start).FirstOrDefault();
        if (startTemplate == null) { return false; }

        PlacedRoom start = new(startTemplate, Vector2Int.zero);
        layout.Add(start);

        int combatCount = random.NextInRange(definition.CombatRooms);
        int mainCount = Mathf.CeilToInt(combatCount * MainPathShare);

        return TryPlaceMainPath(start, mainCount, out PlacedRoom boss)
            && TryPlaceBranches(RoomType.Combat, combatCount - mainCount, boss.Depth)
            && TryPlaceBranches(RoomType.Altar, random.NextInRange(definition.AltarRooms), boss.Depth)
            && TryPlaceBranches(RoomType.Chest, random.NextInRange(definition.ChestRooms), boss.Depth)
            && TryPlaceBranches(RoomType.Shop, random.NextInRange(definition.ShopRooms), boss.Depth);
    }

    private bool TryPlaceMainPath(PlacedRoom start, int combatCount, out PlacedRoom boss)
    {
        boss = null;
        PlacedRoom last = start;

        for (int i = 0; i < combatCount; i++)
        {
            if (!TryPlace(RoomType.Combat, new[] { last }, out last)) { return false; }
        }

        return TryPlace(RoomType.Boss, new[] { last }, out boss)
            && TryPlace(RoomType.Exit, new[] { boss }, out _);
    }

    // The branches grow from the start and the combat rooms, so nothing else is joined to the boss or the exit
    private bool TryPlaceBranches(RoomType type, int count, int bossDepth)
    {
        for (int i = 0; i < count; i++)
        {
            List<PlacedRoom> parents = layout.Rooms
                .Where(room => room.Type is RoomType.Start or RoomType.Combat && room.Depth + 1 < bossDepth)
                .ToList();

            if (!TryPlace(type, parents, out _)) { return false; }
        }

        return true;
    }

    private bool TryPlace(RoomType type, IReadOnlyList<PlacedRoom> parents, out PlacedRoom placed)
    {
        var exits = parents.SelectMany(parent => parent.FreeDoors.Select(door => (parent, door))).ToList();
        random.Shuffle(exits);

        foreach (RoomTemplate template in GetTemplates(type))
        {
            List<RoomDoor> entrances = template.Doors.ToList();
            random.Shuffle(entrances);

            foreach (var (parent, exit) in exits)
            {
                foreach (RoomDoor entrance in entrances.Where(door => door.Direction == -exit.direction))
                {
                    Corridor corridor = new(exit.cell, exit.direction, random.NextInRange(definition.CorridorLength));
                    placed = new PlacedRoom(template, corridor.End - template.GetCell(entrance), corridor, parent.Depth + 1);
                    if (!layout.Fits(placed)) { continue; }

                    layout.Add(placed);
                    parent.UseDoor(exit.cell);
                    return true;
                }
            }
        }

        placed = null;
        return false;
    }

    // In random order, but first those that appear less in the floor
    private IEnumerable<RoomTemplate> GetTemplates(RoomType type)
    {
        List<RoomTemplate> templates = definition.GetRooms(type).ToList();
        random.Shuffle(templates);

        return templates.OrderBy(template => layout.Rooms.Count(room => room.Template == template)).ToList();
    }

    private bool IsBossFarthest()
    {
        Dictionary<Vector2Int, int> steps = layout.GetStepsFromStart();
        int bossSteps = steps[layout.GetRoom(RoomType.Boss).Entrance.End];

        return layout.Rooms
            .Where(room => room.Type is not (RoomType.Start or RoomType.Boss or RoomType.Exit))
            .All(room => steps[room.Entrance.End] < bossSteps);
    }
}
