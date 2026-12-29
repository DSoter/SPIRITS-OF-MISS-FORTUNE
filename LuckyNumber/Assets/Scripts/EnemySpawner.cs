using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = Unity.Mathematics.Random;

// Fills the tiles around it with random enemies until it runs out of tokens
public class EnemySpawner : MonoBehaviour
{
    [SerializeField] Dictionary<string, EnemyData> enemiesTypes;
    public EnemiesManager enemiesManager { set; get; }
    
    [Serializable]
    public struct EnemyData
    {
        public GameObject enemyPrefab;
        [Tooltip("Probability of being chosen against the other types, and tokens that it costs.")]
        public int weigth;
    }

    [SerializeField] int maxTokens;
    [SerializeField] int spawnRange;

    private void Start()
    {
        enemiesManager = FindAnyObjectByType<EnemiesManager>();
        SpendAllTokens();
    }

    private void SpendAllTokens()
    {
        Random random = GameManager.Instance.runManager.CreateRandom(RandomStream.Enemies, transform.position);

        List<EnemyData> types = enemiesTypes.Values.ToList();
        List<int> weights = types.Select(type => type.weigth).ToList();

        List<Vector3> tiles = GetFreeTiles();
        random.Shuffle(tiles);

        int currentTokens = maxTokens;
        foreach (Vector3 tile in tiles)
        {
            if (currentTokens <= 0) { return; }

            EnemyData type = types[random.NextWeightedIndex(weights)];
            SpawnEnemy(type.enemyPrefab, tile);
            currentTokens -= type.weigth;
        }
    }

    private void SpawnEnemy(GameObject enemyPrefab, Vector3 tile)
    {
        Enemy enemy = Instantiate(enemyPrefab, tile, Quaternion.identity).GetComponent<Enemy>();
        enemy.enemiesManager = enemiesManager;
        enemiesManager.EnemiesReferences.Add(enemy);
    }

    // Tiles in range, including the center, without the ones taken by an overlapping spawner
    private List<Vector3> GetFreeTiles()
    {
        List<Vector3> tiles = new();

        for (int x = -spawnRange; x <= spawnRange; x++)
        {
            for (int y = -spawnRange; y <= spawnRange; y++)
            {
                Vector3 tile = transform.position + new Vector3(x, y);
                if (!HasEnemy(tile)) { tiles.Add(tile); }
            }
        }

        return tiles;
    }

    private bool HasEnemy(Vector3 tile)
    {
        return enemiesManager.EnemiesReferences.Any(enemy => enemy != null && enemy.transform.position == tile);
    }
}
