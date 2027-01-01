using UnityEngine;

// Roca que deja un jefe. Bloquea el paso y se rompe a golpes. Es un Enemy para que los ataques la alcancen
public class RockObstacle : Enemy
{
    [SerializeField, Min(1)] private int hitPoints = 2;

    private void Awake()
    {
        actualHealth = hitPoints;
    }

    public override float TakeTurn() => 0;

    // No da karma ni cuenta como enemigo derrotado
    public override void TakeDamage(int damage)
    {
        actualHealth -= damage;
        if (IsDead)
        {
            gameObject.SetActive(false);    // Deja de bloquear ya, sin esperar al final del frame
            Destroy(gameObject);
        }
    }

    public void Crumble() => TakeDamage(actualHealth);
}
