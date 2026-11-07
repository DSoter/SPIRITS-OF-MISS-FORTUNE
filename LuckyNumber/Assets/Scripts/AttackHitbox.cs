using DG.Tweening;
using System.Collections;
using UnityEditor.UI;
using UnityEngine;

public class AttackHitbox : MonoBehaviour
{
    [SerializeField] private int Damage;
    private void Awake()
    {
        StartCoroutine(WaitAndDestroy());
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision != null)
        {
            if (collision.gameObject.tag == "Enemy")
            {
                //Lo comentamos porque todavia no existe una clase enemy
                //collision.gameObject.GetComponent<Enemy>().TakeDamage(Damage);
                
            }
        }
    }

    private IEnumerator WaitAndDestroy()
    {
        yield return new WaitForSeconds(0.3f);
        Destroy(gameObject);
    }
}
