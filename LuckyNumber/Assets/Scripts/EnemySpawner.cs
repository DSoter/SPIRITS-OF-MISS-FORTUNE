using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] Dictionary<string, EnemyData> enemiesTypes;
    public EnemiesManager enemiesManager { set; get; }
    
    [Serializable]
    public struct EnemyData
    {
        public GameObject enemyPrefab;
        public int weigth;
    }

    [SerializeField] int maxTokens;
    [SerializeField] int currentTokens;
    [SerializeField] int spawnRange;

    private int rangeForRandom=0;
    private List<Vector3> blankTiles = new List<Vector3>();
    private int maxtiles;
    private void Awake()
    {
        foreach(var key in enemiesTypes.Keys)
        {
            rangeForRandom += enemiesTypes[key].weigth;
        }
        currentTokens = maxTokens;
        maxtiles = (int)Mathf.Pow(spawnRange * 2.0f + 1.0f, 2);
        PreCalculatePosibleTiles();
    }

    public void SpawnEnemy()
    {
        int tokenChosen = UnityEngine.Random.Range(1, rangeForRandom+1);
        int totalWeight = 0;
        foreach (var key in enemiesTypes.Keys)
        {
            totalWeight += enemiesTypes[key].weigth;
            if (totalWeight <= tokenChosen)
            {
                currentTokens -= enemiesTypes[key].weigth;
                Instantiate(enemiesTypes[key].enemyPrefab, blankTiles[0], Quaternion.identity);
                blankTiles.RemoveAt(0);
                Enemy res = enemiesTypes[key].enemyPrefab.GetComponent<Enemy>();  
                enemiesManager.EnemiesReferences.Add(res);
            }
        }
    }
    public void SpendAllTokens()
    {
        while (true)
        {
            Debug.Log("Estoy en spend all tokens");
            if(currentTokens <= 0 || blankTiles.Count<=0) { return; }
            SpawnEnemy();
        }
    }
    
    //Fisher - Yates shuffle
    public static void Shuffle(List<Vector3> list)
    {
        System.Random rng = new System.Random();
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            Vector3 value = list[k];
            list[k] = list[n];
            list[n] = value;
        }
    }
    private void PreCalculatePosibleTiles()
    {
        int negativeSpawnRange = -spawnRange;
        Debug.Log(negativeSpawnRange);
        Debug.Log(spawnRange);
        for (int x = -spawnRange; x <= spawnRange; x++)
        {
            for (int y = -spawnRange; y <= spawnRange; y++)
            {
                blankTiles.Add(new Vector3(x, y, 0));
            }
        }
        Debug.Log($"Longitud de blankTiles {blankTiles.Count}");
        Shuffle(blankTiles);
        Debug.Log($"Longitud de blankTiles {blankTiles.Count}");
    }

    //Hacer toda la logica, se spawnean en lugares aleaorios en el rango, incluido el centro

}
