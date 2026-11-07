using DG.Tweening;
using System.Collections;
using UnityEditor.UI;
using UnityEngine;

public class AttackHitbox : MonoBehaviour
{
    public int Damage { get; set; }
    private void Awake()
    {
        StartCoroutine(WaitAndDestroy());
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision != null)
        {
            Debug.Log("El ataque ha chocado contra algo");
            if (collision.gameObject.tag == "Enemy")
            {
                Debug.Log("Ha chocado contra un enemigo el ataque");
                //Lo comentamos porque todavia no existe una clase enemy
                collision.gameObject.GetComponent<Enemy>().TakeDamage(Damage);
                
            }
        }
    }

    private IEnumerator WaitAndDestroy()
    {
        yield return new WaitForSeconds(0.3f);
        Destroy(transform.parent.gameObject);
    }
}
