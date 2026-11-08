using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemiesManager : MonoBehaviour
{
    [SerializeField] MovingPlayer playerReference;

    [SerializeField] GameObject testingEnemy;
    private List<Enemy> enemiesReferences = new List<Enemy>();
    [SerializeField] Transform enemySpawner;

    public MovingPlayer PlayerReference {  get { return playerReference; } }
    

    private void Awake()
    {
        Enemy enemyTestReference = Instantiate(testingEnemy, enemySpawner.position, Quaternion.identity).GetComponent<Enemy>();
        enemyTestReference.enemiesManager = this;
        enemiesReferences.Add(enemyTestReference);
    }
    public IEnumerator DoEnemiesActions()
    {
        foreach (Enemy enemy in enemiesReferences)
        {
            if (enemy != null)
            {
                enemy.TakeTurn();
                yield return new WaitForSeconds(enemy.enemyActionDuration);
            }
            else
            {
                enemiesReferences.Remove(enemy);
            }
        }
    }
}
