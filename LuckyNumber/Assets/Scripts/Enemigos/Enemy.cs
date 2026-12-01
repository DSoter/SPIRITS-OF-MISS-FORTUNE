using DG.Tweening;
using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] int maxHealth;
    [SerializeField] float durationDeathSeconds = 0.3f;
    [SerializeField] float durationAction = 0.3f;
    [SerializeField] GameObject emptyParent;
    [SerializeField] int karmaNumber;

    [SerializeField] private float tileSize = 1f;
    [SerializeField] private float cornerInset = 0.01f; // Separación para que no salga de la casilla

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

    protected void NosDespertamos()
    {
        actualHealth = maxHealth;
    }
    public virtual void TakeDamage(int damage)
    {
        actualHealth -= damage;
        Debug.Log($"El enemigo ha recibido {damage} puntos de daño");

        if (actualHealth <= 0) {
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
        Vector3 playerPosition = enemiesManager.PlayerReference.transform.position;
        if (Mathf.Abs(playerPosition.x - transform.position.x) >=10 || Mathf.Abs(playerPosition.y - transform.position.y) >= 7)
        {
            return true;
        }
        return false;
    }
    protected Vector3 TurnToPlayerEvadingWalls()
    {
        Vector3 playerPosition = enemiesManager.PlayerReference.transform.position;
        Vector3 lookingDirection;
        float x = playerPosition.x - transform.position.x;
        float y = playerPosition.y - transform.position.y;
        if (Mathf.Abs(x) == 0)
        {
            if (y == 1) { return Vector3.up; }
            if (y == -1) { return Vector3.down; }
        }
        if (Mathf.Abs(y) == 0)
        {
            if (x == 1) { return Vector3.right; }
            if (x == -1) { return Vector3.left; }
        }
        if (Mathf.Abs(x) >= Mathf.Abs(y))
        {
            if (x < 0)
            {
                lookingDirection = Vector3.left;
                if (!isPathEnemyFree(lookingDirection, Mathf.Abs(x)))
                {
                    if (y < 0)
                    {
                        lookingDirection = Vector3.down;
                        if (isPathEnemyFree(lookingDirection, Mathf.Abs(y)))
                        {
                            return lookingDirection;
                        }
                        else
                        {
                            lookingDirection = Vector3.up;
                            if (isPathEnemyFree(lookingDirection, Mathf.Abs(y)))
                                return lookingDirection;
                            else { return Vector3.right; }
                        }
                    }
                    else
                    {
                        lookingDirection = Vector3.up;
                        if (isPathEnemyFree(lookingDirection, Mathf.Abs(y)))
                        {
                            return lookingDirection;
                        }
                        else
                        {
                            lookingDirection = Vector3.down;
                            if (isPathEnemyFree(lookingDirection, Mathf.Abs(y)))
                                return lookingDirection;
                            else { return Vector3.right; }
                        }
                    }
                }
                else { return lookingDirection; }

            }
            else
            {
                lookingDirection = Vector3.right;
                if (!isPathEnemyFree(lookingDirection, Mathf.Abs(x)))
                {
                    if (y < 0)
                    {
                        lookingDirection = Vector3.down;
                        if (isPathEnemyFree(lookingDirection, Mathf.Abs(y)))
                        {
                            return lookingDirection;
                        }
                        else
                        {
                            lookingDirection = Vector3.up;
                            if (isPathEnemyFree(lookingDirection, Mathf.Abs(y)))
                                return lookingDirection;
                            else { return Vector3.left; }
                        }
                    }
                    else
                    {
                        lookingDirection = Vector3.up;
                        if (isPathEnemyFree(lookingDirection, Mathf.Abs(y)))
                        {
                            return lookingDirection;
                        }
                        else
                        {
                            lookingDirection = Vector3.down;
                            if (isPathEnemyFree(lookingDirection, Mathf.Abs(y)))
                                return lookingDirection;
                            else { return Vector3.right; }
                        }
                    }
                }
                else { return lookingDirection; }
            }
        }
        else
        {
            if (y < 0)
            {
                lookingDirection = Vector3.down;
                if (!isPathEnemyFree(lookingDirection, Mathf.Abs(y)))
                {
                    if (x < 0)
                    {
                        lookingDirection = Vector3.left;
                        if (isPathEnemyFree(lookingDirection, Mathf.Abs(x)))
                        {
                            return lookingDirection;
                        }
                        else
                        {
                            lookingDirection = Vector3.right;
                            if (isPathEnemyFree(lookingDirection, Mathf.Abs(x)))
                                return lookingDirection;
                            else { return Vector3.up; }
                        }
                    }
                    else
                    {
                        lookingDirection = Vector3.right;
                        if (isPathEnemyFree(lookingDirection, Mathf.Abs(x)))
                        {
                            return lookingDirection;
                        }
                        else
                        {
                            lookingDirection = Vector3.left;
                            if (isPathEnemyFree(lookingDirection, Mathf.Abs(x)))
                                return lookingDirection;
                            else { return Vector3.up; }
                        }
                    }
                }
                else { return lookingDirection; }

            }
            else
            {
                lookingDirection = Vector3.up;
                if (!isPathEnemyFree(lookingDirection, Mathf.Abs(y)))
                {
                    if (x < 0)
                    {
                        lookingDirection = Vector3.left;
                        if (isPathEnemyFree(lookingDirection, Mathf.Abs(x)))
                        {
                            return lookingDirection;
                        }
                        else
                        {
                            lookingDirection = Vector3.right;
                            if (isPathEnemyFree(lookingDirection, Mathf.Abs(x)))
                                return lookingDirection;
                            else { return Vector3.down; }
                        }
                    }
                    else
                    {
                        lookingDirection = Vector3.right;
                        if (isPathEnemyFree(lookingDirection, Mathf.Abs(x)))
                        {
                            return lookingDirection;
                        }
                        else
                        {
                            lookingDirection = Vector3.left;
                            if (isPathEnemyFree(lookingDirection, Mathf.Abs(x)))
                                return lookingDirection;
                            else { return Vector3.down; }
                        }
                    }
                }
                else { return lookingDirection; }
            }
        }
    }
    protected Vector3 TurnToPlayer()
    {
        Vector3 playerPosition = enemiesManager.PlayerReference.transform.position;
        Vector3 lookingDirection;
        float x = playerPosition.x - transform.position.x;
        float y = playerPosition.y - transform.position.y;
        if (Mathf.Abs(x) == 0)
        {
            if (y == 1) { return Vector3.up; }
            if (y == -1) { return Vector3.down; }
        }
        if (Mathf.Abs(y) == 0)
        {
            if (x == 1) { return Vector3.right; }
            if (x == -1) { return Vector3.left; }
        }
        if (Mathf.Abs(x) >= Mathf.Abs(y))
        {
            if (x < 0)
            {
                lookingDirection = Vector3.left;
                if (!isPathFree(lookingDirection, Mathf.Abs(x)))
                {
                    if (y < 0)
                    {
                        lookingDirection = Vector3.down;
                        if (isPathFree(lookingDirection, Mathf.Abs(y)))
                        {
                            return lookingDirection;
                        }
                        else
                        {
                            if (!isPathFree(Vector3.up, 1))
                            {
                                return Vector3.zero;
                            }
                            return Vector3.up;
                        }
                    }
                    else
                    {
                        lookingDirection = Vector3.up;
                        if (isPathFree(lookingDirection, Mathf.Abs(y)))
                        {

                            return lookingDirection;
                        }
                        else
                        {
                            if (!isPathFree(Vector3.down, 1))
                            {
                                return Vector3.zero;
                            }
                            return Vector3.down;
                        }
                    }
                }
                else { return lookingDirection; }

            }
            else
            {
                lookingDirection = Vector3.right;
                if (!isPathFree(lookingDirection, Mathf.Abs(x)))
                {
                    if (y < 0)
                    {
                        lookingDirection = Vector3.down;
                        if (isPathFree(lookingDirection, Mathf.Abs(y)))
                        {
                            return lookingDirection;
                        }
                        else
                        {
                            if (!isPathFree(Vector3.up, 1))
                            {
                                return Vector3.zero;
                            }
                            return Vector3.up;
                        }
                    }
                    else
                    {
                        lookingDirection = Vector3.up;
                        if (isPathFree(lookingDirection, Mathf.Abs(y)))
                        {
                            return lookingDirection;
                        }
                        else
                        {
                            if (!isPathFree(Vector3.down, 1))
                            {
                                return Vector3.zero;
                            }
                            return Vector3.down;
                        }
                    }
                }
                else { return lookingDirection; }
            }
        }
        else
        {
            if (y < 0)
            {
                lookingDirection = Vector3.down;
                if (!isPathFree(lookingDirection, Mathf.Abs(y)))
                {
                    if (x < 0)
                    {
                        lookingDirection = Vector3.left;
                        if (isPathFree(lookingDirection, Mathf.Abs(x)))
                        {
                            return lookingDirection;
                        }
                        else
                        {
                            if (!isPathFree(Vector3.right, 1))
                            {
                                return Vector3.zero;
                            }
                            return Vector3.right;
                        }
                    }
                    else
                    {
                        lookingDirection = Vector3.right;
                        if (isPathFree(lookingDirection, Mathf.Abs(x)))
                        {
                            return lookingDirection;
                        }
                        else
                        {
                            if (!isPathFree(Vector3.left, 1))
                            {
                                return Vector3.zero;
                            }
                            return Vector3.left;
                        }
                    }
                }
                else { return lookingDirection; }

            }
            else
            {
                lookingDirection = Vector3.up;
                if (!isPathFree(lookingDirection, Mathf.Abs(y)))
                {
                    if (x < 0)
                    {
                        lookingDirection = Vector3.left;
                        if (isPathFree(lookingDirection, Mathf.Abs(x)))
                        {
                            return lookingDirection;
                        }
                        else
                        {
                            if (!isPathFree(Vector3.right, 1))
                            {
                                return Vector3.zero;
                            }
                            return Vector3.right;
                        }
                    }
                    else
                    {
                        lookingDirection = Vector3.right;
                        if (isPathFree(lookingDirection, Mathf.Abs(x)))
                        {
                            return lookingDirection;
                        }
                        else
                        {
                            if (!isPathFree(Vector3.left, 1))
                            {
                                return Vector3.zero;
                            }
                            return Vector3.left;
                        }
                    }
                }
                else { return lookingDirection; }
            }
        }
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


    protected bool isPathFree(Vector3 lookingDirection, float raycastLentgh)
    {
        Vector3 perpendicular = new Vector3(-lookingDirection.y, lookingDirection.x, 0f);
        float sideOffset = tileSize * 0.5f - cornerInset/2;

        Vector3 edgeCenter = transform.position + lookingDirection * (1 - cornerInset);

        Vector3[] origins =
        {
        edgeCenter,                                // centro
        edgeCenter + perpendicular * sideOffset,   // esquina 1
        edgeCenter - perpendicular * sideOffset    // esquina 2
    };

        foreach (Vector3 origin in origins)
        {
            Debug.DrawRay(origin, lookingDirection * raycastLentgh, Color.red, 0.5f);
            if (!IsRayFree(origin, lookingDirection, raycastLentgh))
                return false;   // si cualquiera de los tres choca, no está libre
        }
        return true;
    }
    protected bool isPathEnemyFree(Vector3 lookingDirection, float raycastLentgh)
    {

        Vector3 perpendicular = new Vector3(-lookingDirection.y, lookingDirection.x, 0f);
        float sideOffset = tileSize * 0.5f - cornerInset / 2;

        Vector3 edgeCenter = transform.position + lookingDirection * (1 - cornerInset);

        Vector3[] origins =
        {
        edgeCenter,                                // centro
        edgeCenter + perpendicular * sideOffset,   // esquina 1
        edgeCenter - perpendicular * sideOffset    // esquina 2
    };

        foreach (Vector3 origin in origins)
        {
            Debug.DrawRay(origin, lookingDirection * raycastLentgh, Color.red, 0.5f);
            if (!IsRayFreeCrows(origin, lookingDirection, raycastLentgh))
                return false;   // si cualquiera de los tres choca, no está libre
        }
        return true;
    }
    private bool IsRayFree(Vector3 origin, Vector3 direction, float length)
    {
        RaycastHit2D[] hits = Physics2D.RaycastAll(origin, direction, length);
        foreach (RaycastHit2D hit in hits)
        {
            string tag = hit.collider.tag;
            if (tag == "Wall" || tag == "Enemy" || tag == "Pickup")
                return false;
            if (tag == "Player")
                return true;
        }
        return true;
    }
    private bool IsRayFreeCrows(Vector3 origin, Vector3 direction, float length)
    {
        RaycastHit2D[] hits = Physics2D.RaycastAll(origin, direction, length);
        foreach (RaycastHit2D hit in hits)
        {
            string tag = hit.collider.tag;
            if ( tag == "Enemy")
                return false;
            if (tag == "Player")
                return true;
        }
        return true;
    }
    protected void Attack(Vector3 lookingDirection, EnemyAttack enemyAttack)
    {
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
        transform.DOMove(transform.position + lookingDirection, enemyActionDuration);
        yield return new WaitForSeconds(enemyActionDuration);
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
