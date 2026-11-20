using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.Tilemaps;

public class EnemiesManager : MonoBehaviour
{
    [SerializeField] MovingPlayer playerReference;

    [SerializeField] GameObject testingEnemy;

    private List<Enemy> enemiesReferences = new List<Enemy>();
    public List<Enemy> EnemiesReferences {  get { return enemiesReferences; } set { enemiesReferences = value; } }
    [SerializeField] Transform[] enemySpawners;

    public MovingPlayer PlayerReference {  get { return playerReference; } set { playerReference = value; } }
    private PreviewManager previewManager;
    

    private void Awake()
    {
        playerReference = FindAnyObjectByType<MovingPlayer>();
        //foreach(Transform enemySpawner in enemySpawners)
        //{
        //    if (enemySpawner != null)
        //    {
        //        Debug.Log("Se ha visto un spawner");
        //        EnemySpawner script = enemySpawner.gameObject.GetComponent<EnemySpawner>();
        //        script.enemiesManager = this;
        //        script.SpendAllTokens();
 
        //    }
        //}
        previewManager = FindAnyObjectByType<PreviewManager>();
    }
    public IEnumerator DoEnemiesActions()
    {
        Debug.Log("Dentro de enemies actions");
        foreach (Enemy enemy in enemiesReferences)
        {
            if (playerReference == null) { playerReference = FindAnyObjectByType<MovingPlayer>(); }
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
