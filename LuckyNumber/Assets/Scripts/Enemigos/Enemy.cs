using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] int maxHealth;
    [SerializeField] float durationDeathSeconds = 0.3f;
    [SerializeField] float durationAction = 0.3f;
    [SerializeField] GameObject emptyParent;
    [SerializeField] int karmaNumber;

    public int MaxHealth => maxHealth;
    // Para el glosario del menú de pausa
    public virtual IEnumerable<GlossaryAttack> GlossaryAttacks() { yield break; }

    // Los dormidos no tienen turno, pero siguen ocupando su casilla
    public bool IsAwake { get; set; } = true;


    public EnemiesManager enemiesManager { get; set; }


    private void Awake()
    {
        if(enemiesManager == null)
        {
            Debug.Log("No hay enemiesManager");
            enemiesManager = FindAnyObjectByType<EnemiesManager>(); 
            enemiesManager.EnemiesReferences.Add(this);
        }
        
    }
    public float enemyActionDuration
    {
        get { return durationAction; }
        set { durationAction = value; }
    }
    protected int actualHealth;
    public bool IsDead => actualHealth <= 0;

    protected void NosDespertamos()
    {
        actualHealth = maxHealth;
    }
    public virtual void TakeDamage(int damage)
    {
        actualHealth -= damage;
        IsAwake = true;
        Debug.Log($"El enemigo ha recibido {damage} puntos de daño");

        if (actualHealth <= 0) {
            Discovery.AddEnemy(this);
            AudioManager.Instance.PlaySound("enemy_dead");
            FindAnyObjectByType<CharacterAbilityManager>().AddKarma(karmaNumber);
            StartCoroutine(AnimateAndDestroy());
        }
    }
    private IEnumerator AnimateAndDestroy()
    {
        yield return new WaitForSeconds(durationDeathSeconds);
        GameManager.Instance.enemiesManager.CountEnemyDeath();

        Destroy(gameObject);
    }
    public virtual float TakeTurn()
    {
        if (IsVeryFar())
        {
            return 0;
        }
        return durationAction;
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
    protected bool IsNextToPlayer()
    {
        Vector3 playerPosition  = enemiesManager.PlayerReference.transform.position;
        if (Mathf.Abs(playerPosition.x - transform.position.x) + Mathf.Abs(playerPosition.y - transform.position.y) <= 1)
        {
            return true;
        }
        return false;
    }
    protected bool IsVeryFar()
    {
        return !enemiesManager.IsInsideMap(this);
    }

    // Los enemigos que atraviesan muros lo sobrescriben
    public virtual bool CanPassWalls => false;
    // Lado en casillas: 1 = 1x1, 2 = 2x2
    public virtual int Size => 1;

    // Casilla a la que va mientras dura la animación; si no, donde está
    private Vector3? moveTarget;
    public Vector3 LogicalPosition => moveTarget ?? transform.position;
    public bool IsMoving => moveTarget.HasValue;
    // Lo usa EnemiesManager para saber si en este turno ha golpeado de verdad (no solo preparado)
    public bool HasAttacked { get; set; }
    // EnemiesManager decide cuándo empieza la animación de movimiento
    public bool MovementReleased { get; set; } = true;

    // Dirección del siguiente paso (Vector3.zero si no puede acercarse)
    protected Vector3 StepTowardsPlayer()
    {
        return enemiesManager.GetStepDirection(this);
    }
    // Dirección en línea recta hacia el jugador, para apuntar los ataques
    protected Vector3 DirectionToPlayer()
    {
        Vector3 delta = enemiesManager.PlayerReference.transform.position - transform.position;
        if (Mathf.Abs(delta.x) >= Mathf.Abs(delta.y))
        {
            return delta.x < 0 ? Vector3.left : Vector3.right;
        }
        return delta.y < 0 ? Vector3.down : Vector3.up;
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


    protected void Attack(Vector3 lookingDirection, EnemyAttack enemyAttack)
    {
        HasAttacked = true;
        AudioManager.Instance.PlaySound("enemy_attack");

        if(enemyAttack.attackAnimation == null)
        {
            AttackWithoutRotation(lookingDirection, enemyAttack);
        }
        else
        {
            AttackWithRotation(lookingDirection, enemyAttack);
        }
    }
    protected void AttackWithoutRotation(Vector3 lookingDirection, EnemyAttack enemyAttack)
    {
        Transform parent = Instantiate(emptyParent, transform.position, Quaternion.identity).transform;
        BaseDamageAbility.TileAffected[] tilesToAttack =  enemyAttack.TileAffecteds;
        foreach (var tile in tilesToAttack)
        {
            float x = tile.coordX * lookingDirection.x - tile.coordY * lookingDirection.y;
            float y = tile.coordX * lookingDirection.y - tile.coordY * lookingDirection.x;
            Vector3 attackPosition = new Vector3(x + transform.position.x, y + transform.position.y, 0);
            GameObject attack = Instantiate(enemyAttack.attackHitbox, attackPosition, Quaternion.identity, parent);
            attack.GetComponent<EnemyAttackHitbox>().LifeDuration = enemyActionDuration;
            attack.GetComponent<EnemyAttackHitbox>().Damage = tile.damagePoint;
        }
    }
    protected void AttackWithRotation(Vector3 lookingDirection, EnemyAttack enemyAttack)
    {
        Transform parent = Instantiate(emptyParent, transform.position, Quaternion.identity).transform;
        foreach (BaseDamageAbility.TileAffected tile in enemyAttack.TileAffecteds)
        {
            Vector3 nuevaPosicion = new Vector3(transform.position.x + tile.coordX, transform.position.y + tile.coordY, transform.position.z);
            GameObject attack = Instantiate(enemyAttack.attackHitbox, nuevaPosicion, Quaternion.identity, parent);
            attack.GetComponent<EnemyAttackHitbox>().Damage = tile.damagePoint;
            attack.GetComponent<EnemyAttackHitbox>().LifeDuration = enemyActionDuration;
        }
        Instantiate(enemyAttack.attackAnimation, Vector3.right, Quaternion.identity, parent);
        Vector3 rotationVector = new Vector3(0, 0, lookingDirection.y * (90) + (90 + lookingDirection.x * (-90)) * Mathf.Abs(lookingDirection.x));
        parent.Rotate(rotationVector);
    }
    protected IEnumerator MoveOneTile(Vector3 lookingDirection)
    {
        return MoveTo(transform.position + lookingDirection);
    }
    protected IEnumerator MoveTo(Vector3 target)
    {
        // La casilla se reserva ya, pero la animación espera su turno de moverse
        moveTarget = target;
        while (!MovementReleased) { yield return null; }
        transform.DOMove(moveTarget.Value, enemyActionDuration);
        yield return new WaitForSeconds(enemyActionDuration);
        moveTarget = null;
    }
    protected void PrepareAttack(Vector3 lookingDirection,BaseDamageAbility.TileAffected[] tilesToAttack)
    {

        foreach (var tile in tilesToAttack) {
            float x = tile.coordX * lookingDirection.x - tile.coordY * lookingDirection.y;
            float y = tile.coordX * lookingDirection.y - tile.coordY * lookingDirection.x;
            BaseDamageAbility.TileAffected auxTile = new BaseDamageAbility.TileAffected();
            auxTile.coordX = x + transform.position.x;
            auxTile.coordY = y + transform.position.y;
            auxTile.coordZ = 0;
            auxTile.damagePoint = tile.damagePoint;
            enemiesManager.RegisterEnemyAttackTile(auxTile);
        }
    }
}
