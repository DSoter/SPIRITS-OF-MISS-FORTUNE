using DG.Tweening;
using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] int maxHealth;
    [SerializeField] float durationDeathSeconds = 0.3f;
    [SerializeField] float durationAction = 0.3f;
    public EnemiesManager enemiesManager { get; set; }

    public float enemyActionDuration
    {
        get { return durationAction; }
        set { durationAction = value; }
    }
    private int actualHealth;

    private void Awake()
    {
        actualHealth = maxHealth;
    }
    public void TakeDamage(int damage)
    {
        actualHealth -= damage;
        Debug.Log($"Ha recibido {damage} puntos de daño");
        if (actualHealth <= 0) {
            StartCoroutine(AnimateAndDestroy());
        }
    }
    private IEnumerator AnimateAndDestroy()
    {
        yield return new WaitForSeconds(durationDeathSeconds);
        Destroy(gameObject);
    }
    public virtual void TakeTurn()
    {
        
    }
    protected bool CanMoveThisDirection(Vector3 lookingDirection)
    {
        if (isMovingTowardsAWall(lookingDirection))
        {
            return false;
        }
        if (isMovingTowardsPlayer(lookingDirection)){
            return false;
        }
        return true;
    }
    protected bool IsNextToPlayer(Vector3 lookingDirection)
    {
        Vector3 playerPosition  = enemiesManager.PlayerReference.transform.position;
        if (Mathf.Abs(playerPosition.x - lookingDirection.x) + Mathf.Abs(playerPosition.y - lookingDirection.y) <= 1)
        {
            return true;
        }
        return false;
    }
    protected bool isMovingTowardsPlayer(Vector3 lookingDirection)
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position + lookingDirection * 0.9f, lookingDirection, 0.5f);
        if (hit.collider != null)
        {
            
            //se ha detectado algo a 1 o menos
            string tag = hit.collider.tag;
            if (tag == "Player")
            {
                return true;
            }
        }
        return false;
    }
    protected bool isMovingTowardsAWall(Vector3 lookingDirection)
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position+lookingDirection*0.9f, lookingDirection, 0.5f);
        Debug.Log(lookingDirection);
        if (hit.collider != null)
        {
            //se ha detectado algo a 1 o menos
            string tag = hit.collider.tag;
            if (tag == "Wall")
            {
                return true;
            }
        }
        return false;
    }
    protected void Attack(Vector3 lookingDirection)
    {
        Debug.Log("Ha atacado al jugador");
    }
    protected IEnumerator MoveOneTile(Vector3 lookingDirection)
    {
        transform.DOMove(transform.position + lookingDirection, enemyActionDuration);
        yield return new WaitForSeconds(enemyActionDuration);
    }
    protected void PrepareAttack(Vector3 lookingDirection, int damage)
    {
        return;
    }
}
