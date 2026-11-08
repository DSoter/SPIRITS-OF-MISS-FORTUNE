using DG.Tweening;
using System.Collections;
using UnityEditor.UI;
using UnityEngine;

public class AttackHitbox : MonoBehaviour
{
    public int Damage { get; set; }
    private float lifeDuration = 0.3f;
    public float LifeDuration { 
        get { return lifeDuration; }
        set { lifeDuration = value; }
    }
    private void Awake()
    {
        StartCoroutine(WaitAndDestroy());
    }
    protected virtual void OnTriggerEnter2D(Collider2D collision)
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
        yield return new WaitForSeconds(lifeDuration);
        Destroy(transform.parent.gameObject);
    }
}
