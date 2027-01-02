using UnityEngine;

// Lo que se ha encontrado en alguna partida, guardado en las preferencias. El glosario enseña solo eso
public static class Discovery
{
    // La sala de pruebas lo apaga, porque allí no se juega una partida
    public static bool IsRecording { get; set; } = true;

    public static bool HasAttack(BaseDamageAbility attack) => Has(Key(attack));
    public static bool HasCharm(AmuletData charm) => Has(Key(charm));
    public static bool HasEnemy(Enemy enemy) => Has(Key(enemy));

    public static void AddAttack(BaseDamageAbility attack) => Add(Key(attack));
    public static void AddCharm(AmuletData charm) => Add(Key(charm));
    public static void AddEnemy(Enemy enemy) => Add(Key(enemy));

    // Para las herramientas del editor: marcan o borran saltándose IsRecording
    public static void Set(BaseDamageAbility attack, bool found) => Set(Key(attack), found);
    public static void Set(AmuletData charm, bool found) => Set(Key(charm), found);
    public static void Set(Enemy enemy, bool found) => Set(Key(enemy), found);

    private static string Key(BaseDamageAbility attack) => "Found.Attack." + attack.name;
    private static string Key(AmuletData charm) => "Found.Charm." + charm.name;
    // Cada enemigo tiene su script; el nombre del objeto cambia de una escena a otra
    private static string Key(Enemy enemy) => "Found.Enemy." + enemy.GetType().Name;

    private static bool Has(string key) => PlayerPrefs.GetInt(key, 0) == 1;

    private static void Add(string key)
    {
        if (IsRecording && !Has(key)) { Set(key, true); }
    }

    private static void Set(string key, bool found)
    {
        if (found) { PlayerPrefs.SetInt(key, 1); }
        else { PlayerPrefs.DeleteKey(key); }
        PlayerPrefs.Save();
    }
}
