using System;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] Dictionary<string, EnemyData> enemiesTypes;
    
    [Serializable]
    public struct EnemyData
    {
        GameObject enemyPrefab;
        int weigth;
    }

    [SerializeField] int maxTokens;
    [SerializeField] int currentTokens;
    [SerializeField] int spawnRange;

    //Hacer toda la logica, se spawnean en lugares aleaorios en el rango

    //Arreglar q los esqueletos se pueden meter entre las rocas

}
