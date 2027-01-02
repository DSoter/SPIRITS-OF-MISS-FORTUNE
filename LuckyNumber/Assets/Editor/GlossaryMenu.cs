using UnityEditor;

// Para probar el glosario sin tener que jugar
public static class GlossaryMenu
{
    [MenuItem("Tools/Glosario/Descubrir todo")]
    private static void UnlockAll() => SetAll(true);

    [MenuItem("Tools/Glosario/Borrar lo descubierto")]
    private static void Forget() => SetAll(false);

    private static void SetAll(bool found)
    {
        GlossaryData data = AssetDatabase.LoadAssetAtPath<GlossaryData>("Assets/SOs/Glossary.asset");
        foreach (BaseDamageAbility attack in data.attacks) { Discovery.Set(attack, found); }
        foreach (Enemy enemy in data.enemies) { Discovery.Set(enemy, found); }
        foreach (AmuletData charm in data.charms) { Discovery.Set(charm, found); }
        foreach (CurseData curse in data.curses) { Discovery.Set(curse, found); }
    }
}
