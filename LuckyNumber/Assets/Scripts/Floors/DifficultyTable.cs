using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Peso de cada enemigo y dificultad de las salas de cada piso. Los bosses no se ponen aquí
[CreateAssetMenu(menuName = "Salas/Tabla de dificultad")]
public class DifficultyTable : ScriptableObject
{
    [Serializable]
    private struct EnemyWeight
    {
        public Enemy enemy;
        [Min(1)] public int weight;
    }

    [Serializable]
    private struct Level
    {
        [Tooltip("Suma máxima de los pesos de los enemigos de una sala.")]
        [Min(1)] public int budget;
        [Tooltip("Los enemigos que pesen más que esto no salen en este piso.")]
        [Min(1)] public int maxWeight;
    }

    [SerializeField] private EnemyWeight[] enemies;
    [Tooltip("Uno por piso, del primero al último.")]
    [SerializeField] private Level[] levels;

    public int LevelCount => levels.Length;
    public int Budget(int level) => levels[level].budget;
    public int Weight(Enemy prefab) => enemies.FirstOrDefault(e => e.enemy == prefab).weight;

    // Enemigos de una sala del piso indicado (empezando en 0), como mucho uno por hueco
    public List<Enemy> Compose(int level, int slots, System.Random random)
    {
        EnemyWeight[] valid = enemies.Where(e => e.enemy != null).ToArray();
        int[] weights = valid.Select(e => e.weight).ToArray();

        return EncounterComposer.Compose(weights, levels[level].budget, levels[level].maxWeight, slots, random)
            .Select(i => valid[i].enemy)
            .ToList();
    }
}
