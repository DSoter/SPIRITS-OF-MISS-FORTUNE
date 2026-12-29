using System;
using UnityEditor;
using UnityEngine;

// Inspector of a room: adds its elements and shows what is left to fix
[CustomEditor(typeof(RoomTemplate))]
public class RoomTemplateEditor : Editor
{
    public override void OnInspectorGUI()
    {
        RoomTemplate room = (RoomTemplate)target;

        DrawDefaultInspector();
        EditorGUILayout.Space();

        if (GUILayout.Button("Añadir puerta")) { AddElement<RoomDoor>(room, "Door"); }
        if (GUILayout.Button("Añadir marcador")) { ShowMarkerMenu(room); }
        if (GUILayout.Button("Validar")) { RoomBaker.Bake(room); }

        EditorGUILayout.Space();
        DrawResult(room);
    }

    private static void DrawResult(RoomTemplate room)
    {
        foreach (string error in room.Errors)
        {
            EditorGUILayout.HelpBox(error, MessageType.Error);
        }

        if (room.IsValid)
        {
            EditorGUILayout.HelpBox($"Sala válida: {room.Interior.Count} casillas de suelo y {room.Doors.Length} puertas.", MessageType.Info);
        }
    }

    private static void ShowMarkerMenu(RoomTemplate room)
    {
        GenericMenu menu = new();
        foreach (MarkerType type in Enum.GetValues(typeof(MarkerType)))
        {
            menu.AddItem(new GUIContent(type.ToString()), false, () => AddElement<RoomMarker>(room, type.ToString()).Initialize(type));
        }

        menu.ShowAsContext();
    }

    // The new element appears in the center of the scene view
    private static T AddElement<T>(RoomTemplate room, string name) where T : Component
    {
        GameObject element = new(name);
        element.transform.SetParent(room.transform, false);
        GameObjectUtility.EnsureUniqueNameForSibling(element);

        if (SceneView.lastActiveSceneView != null)
        {
            Vector3 position = SceneView.lastActiveSceneView.pivot;
            element.transform.position = new Vector3(Mathf.Floor(position.x) + 0.5f, Mathf.Floor(position.y) + 0.5f);
        }

        T component = element.AddComponent<T>();
        Undo.RegisterCreatedObjectUndo(element, $"Add {name}");
        Selection.activeGameObject = element;

        return component;
    }
}
