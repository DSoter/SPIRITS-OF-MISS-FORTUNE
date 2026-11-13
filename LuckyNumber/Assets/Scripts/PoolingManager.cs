using UnityEngine;
using System.Collections.Generic;

public class PoolingManager : MonoBehaviour
{
    [Header("Objects to pool")]
    [SerializeField] GameObject playerAttackPreview;
    [SerializeField] GameObject enemyAttackPreview;
    [SerializeField] GameObject curseAttackPreview;

    List<GameObject> poolPlayerAttackPreview = new List<GameObject>();
    List<GameObject> poolEnemyAttackPreview = new List<GameObject>();
    List<GameObject> poolCurseAttackPreview = new List<GameObject>();

    private GameObject SpawnObjectFromPool(GameObject objPrefab, List<GameObject> pool, Vector3 location){
        {
            for (int i = 0; i < pool.Count; i++)
            {
                if (pool[i].activeInHierarchy == false)
                {
                    pool[i].transform.position = location;
                    pool[i].gameObject.SetActive(true);
                    return pool[i];
                }
            }
            GameObject obj = Instantiate(objPrefab, location, Quaternion.identity);
            pool.Add(obj);
            return obj;
        }
    }
    public GameObject GetPlayerAttackPreview(Vector3 location)
    {
        return SpawnObjectFromPool(playerAttackPreview,poolPlayerAttackPreview,location);
    }
    public GameObject GetEnemyAttackPreview(Vector3 location)
    {
        return SpawnObjectFromPool(enemyAttackPreview, poolEnemyAttackPreview, location);
    }
    public GameObject GetCurseAttackPreview(Vector3 location)
    {
        return SpawnObjectFromPool(curseAttackPreview, poolCurseAttackPreview, location);
    }
}
