using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Inspector of a marker: shows only what its type uses, with a checkbox for each enemy that can appear
[CustomEditor(typeof(RoomMarker)), CanEditMultipleObjects]
public class RoomMarkerEditor : Editor
{
    private const string EnemiesFolder = "Assets/Prefabs/Enemies";

    private List<Enemy> availableEnemies;

    private IEnumerable<RoomMarker> Markers => targets.Cast<RoomMarker>();

    private void OnEnable()
    {
        availableEnemies = FindEnemies();
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        EditorGUILayout.PropertyField(serializedObject.FindProperty("type"));

        bool haveEnemies = Markers.All(marker => marker.Type == MarkerType.Enemies);
        if (haveEnemies) { EditorGUILayout.PropertyField(serializedObject.FindProperty("range")); }

        serializedObject.ApplyModifiedProperties();

        if (haveEnemies) { DrawEnemies(); }
    }

    private void DrawEnemies()
    {
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Enemigos que pueden aparecer", EditorStyles.boldLabel);

        foreach (Enemy enemy in availableEnemies)
        {
            int count = Markers.Count(marker => marker.Enemies.Contains(enemy));

            EditorGUI.showMixedValue = count > 0 && count < targets.Length;
            EditorGUI.BeginChangeCheck();
            bool isAllowed = EditorGUILayout.ToggleLeft(enemy.name, count == targets.Length);
            if (EditorGUI.EndChangeCheck()) { SetAllowed(enemy, isAllowed); }
        }

        EditorGUI.showMixedValue = false;

        if (Markers.Any(marker => marker.Enemies.Count == 0))
        {
            EditorGUILayout.HelpBox("Sin ninguna casilla marcada, puede aparecer cualquier enemigo de la planta.", MessageType.Info);
        }
    }

    // Each marker keeps the rest of its own enemies
    private void SetAllowed(Enemy enemy, bool isAllowed)
    {
        foreach (RoomMarker marker in Markers)
        {
            List<Enemy> allowed = marker.Enemies.Where(other => other != null && other != enemy).ToList();
            if (isAllowed) { allowed.Add(enemy); }

            using SerializedObject serializedMarker = new(marker);
            SerializedProperty enemies = serializedMarker.FindProperty("enemies");
            enemies.arraySize = allowed.Count;
            for (int i = 0; i < allowed.Count; i++)
            {
                enemies.GetArrayElementAtIndex(i).objectReferenceValue = allowed[i];
            }

            serializedMarker.ApplyModifiedProperties();
        }
    }

    // Without the base of the enemies nor the boss, which has its own marker
    private static List<Enemy> FindEnemies()
    {
        return AssetDatabase.FindAssets("t:Prefab", new[] { EnemiesFolder })
            .Select(AssetDatabase.GUIDToAssetPath)
            .Select(AssetDatabase.LoadAssetAtPath<Enemy>)
            .Where(enemy => enemy != null && enemy.GetType() != typeof(Enemy) && enemy.Size == 1)
            .ToList();
    }
}
