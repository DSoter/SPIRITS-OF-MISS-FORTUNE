using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Menu options to create and check rooms
public static class RoomMenu
{
    private const string RoomsFolder = "Assets/Prefabs/Rooms";
    private const string BasePrefab = RoomsFolder + "/RoomBase.prefab";
    private const string Menu = "Tools/Salas/";

    [MenuItem(Menu + "Nueva sala/Inicio", priority = 0)]
    private static void CreateStart() => Create(RoomType.Start);

    [MenuItem(Menu + "Nueva sala/Combate", priority = 1)]
    private static void CreateCombat() => Create(RoomType.Combat);

    [MenuItem(Menu + "Nueva sala/Cofre", priority = 2)]
    private static void CreateChest() => Create(RoomType.Chest);

    [MenuItem(Menu + "Nueva sala/Altar", priority = 3)]
    private static void CreateAltar() => Create(RoomType.Altar);

    [MenuItem(Menu + "Nueva sala/Tienda", priority = 4)]
    private static void CreateShop() => Create(RoomType.Shop);

    [MenuItem(Menu + "Nueva sala/Jefe", priority = 5)]
    private static void CreateBoss() => Create(RoomType.Boss);

    [MenuItem(Menu + "Nueva sala/Salida", priority = 6)]
    private static void CreateExit() => Create(RoomType.Exit);

    [MenuItem(Menu + "Validar todas", priority = 20)]
    public static void ValidateAll()
    {
        int validRooms = 0;
        int invalidRooms = 0;

        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { RoomsFolder }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (path == BasePrefab) { continue; }

            if (Validate(path)) { validRooms++; }
            else { invalidRooms++; }
        }

        Debug.Log($"Salas válidas: {validRooms}. Salas con errores: {invalidRooms}.");
    }

    private static void Create(RoomType type)
    {
        string folder = $"{RoomsFolder}/{type}";
        Directory.CreateDirectory(folder);
        AssetDatabase.Refresh();

        string path = GetFreePath(folder, type);
        AssetDatabase.CopyAsset(BasePrefab, path);

        using (PrefabUtility.EditPrefabContentsScope scope = new(path))
        {
            scope.prefabContentsRoot.GetComponent<RoomTemplate>().Initialize(type);
        }

        PrefabStageUtility.OpenPrefab(path);
    }

    private static string GetFreePath(string folder, RoomType type)
    {
        int number = 1;
        while (File.Exists(GetPath(folder, type, number))) { number++; }

        return GetPath(folder, type, number);
    }

    private static string GetPath(string folder, RoomType type, int number)
    {
        return $"{folder}/{type}_{number:00}.prefab";
    }

    private static bool Validate(string path)
    {
        using PrefabUtility.EditPrefabContentsScope scope = new(path);
        if (!scope.prefabContentsRoot.TryGetComponent(out RoomTemplate room)) { return true; }

        RoomBaker.Bake(room);
        foreach (string error in room.Errors)
        {
            Debug.LogError($"{path}: {error}", AssetDatabase.LoadAssetAtPath<GameObject>(path));
        }

        return room.IsValid;
    }
}
