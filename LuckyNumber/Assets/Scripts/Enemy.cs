using DG.Tweening;
using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] int maxHealth;
    [SerializeField] float durationDeathSeconds = 0.3f;
    [SerializeField] float durationAction = 0.3f;
    public float enemyActionDuration
    {
        get { return durationAction; }
        set { durationAction = value; }
    }
    private int oddWalk = 0;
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
    public void TakeTurn()
    {
        Debug.Log("Camina");
        if (oddWalk == 0)
        {
            oddWalk = 1;
            Vector3 lookingDirection = new Vector3(0, -1, 0);
            if (isMovingTowardsPlayer(lookingDirection))
            {
                Attack(lookingDirection);
            }else if (isMovingTowardsAWall(lookingDirection))
            {
                Debug.Log("El enemigo es to tonto");
            }
            else {
                //MoveOneTile(lookingDirection);
                transform.DOMove(transform.position + lookingDirection, enemyActionDuration);
            }
                
        }
        else
        {
            oddWalk = 0;
            Vector3 lookingDirection = new Vector3(0, 1, 0);
            if (isMovingTowardsPlayer(lookingDirection))
            {
                Attack(lookingDirection);
            }
            else if (isMovingTowardsAWall(lookingDirection))
            {
                Debug.Log("El enemigo es to tonto");
            }
            else
            {
                //MoveOneTile(lookingDirection);
                transform.DOMove(transform.position + lookingDirection, enemyActionDuration);
            }
        }
    }
    private bool isMovingTowardsPlayer(Vector3 lookingDirection)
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
    private bool isMovingTowardsAWall(Vector3 lookingDirection)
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
    private void Attack(Vector3 lookingDirection)
    {
        //logica de ataque
        Debug.Log("Ha atacado al jugador");
    }
    private IEnumerator MoveOneTile(Vector3 lookingDirection)
    {
        transform.DOMove(transform.position + lookingDirection, enemyActionDuration);
        yield return new WaitForSeconds(enemyActionDuration);
    }
}
