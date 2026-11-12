using System.Collections;
using UnityEngine;

public class CurseAttackHitbox : MonoBehaviour
{
    public int Damage { get; set; }
    public float LifeDuration { get; set; }
    private void Awake()
    {
        StartCoroutine(WaitAndDestroy());
    }
    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision != null)
        {
            Debug.Log("El ataque ha chocado contra algo");
            if (collision.gameObject.tag == "Player")
            {
                Debug.Log("Ha chocado contra un enemigo el ataque");
                //Lo comentamos porque todavia no existe una clase enemy
                FindAnyObjectByType<CharacterAbilityManager>().TakeDamage(Damage);
            }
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
        yield return new WaitForSeconds(0.0001f);
        Debug.Log($"Se va a esperar {LifeDuration} segundos");
        yield return new WaitForSeconds(LifeDuration);
        Destroy(transform.parent.gameObject);
    }

}
