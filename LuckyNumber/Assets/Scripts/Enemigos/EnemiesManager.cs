using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class EnemiesManager : MonoBehaviour
{
    [SerializeField] MovingPlayer playerReference;

    [SerializeField] GameObject testingEnemy;

    private List<Enemy> enemiesReferences = new List<Enemy>();
    [SerializeField] Transform[] enemySpawners;

    public MovingPlayer PlayerReference {  get { return playerReference; } }
    private PreviewManager previewManager;
    

    private void Awake()
    {
        playerReference = FindAnyObjectByType<MovingPlayer>();
        foreach(Transform enemySpawner in enemySpawners)
        {
            if (enemySpawner != null)
            {
                int numberTypesEnemies = enemiesReferences.Count;
                Enemy enemyTestReference = Instantiate(testingEnemy, enemySpawner.position, Quaternion.identity).GetComponent<Enemy>();
                enemyTestReference.enemiesManager = this;
                enemiesReferences.Add(enemyTestReference);
            }
        }
        
        ;
        previewManager = FindAnyObjectByType<PreviewManager>();
    }
    public IEnumerator DoEnemiesActions()
    {
        foreach (Enemy enemy in enemiesReferences)
        {
            if (enemy != null)
            {
                float timeOnAction = enemy.TakeTurn();
                yield return new WaitForSeconds(timeOnAction);
            }
            //else
            //{
            //    enemiesReferences.Remove(enemy);
            //}
        }
    }
    public void RegisterEnemyAttackTile(BaseDamageAbility.TileAffected tile)
    {
        previewManager.RegisterTile(tile, PreviewManager.TypeTile.EnemyAttack);
    }
}
