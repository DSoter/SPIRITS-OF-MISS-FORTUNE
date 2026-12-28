using System.Collections;
using UnityEngine;

public class EnemyAttackHitbox : MonoBehaviour {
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
            if (collision.gameObject.tag == "Player")
            {
                //Lo comentamos porque todavia no existe una clase enemy
                FindAnyObjectByType<CharacterAbilityManager>().TakeDamage(Damage);
            }
        }
    }

    private IEnumerator WaitAndDestroy()
    {
        yield return new WaitForSeconds(0.0001f);
        yield return new WaitForSeconds(LifeDuration);
        Destroy(transform.parent.gameObject);
    }

}
