using UnityEngine;

public class TimerAttack : MonoBehaviour
{
    [SerializeField] private int numberOfTurns;

    private int remainingTurns;
    [SerializeField] BaseDamageAbility.TileAffected[] tilesAffected;
    [SerializeField] GameObject attackHitbox;
    [SerializeField] PreviewManager.TypeTile typeTile;
    public PreviewManager.TypeTile TypeTile { get { return typeTile; } set { typeTile = value; } }
    private PreviewManager previewManager;
    private Vector3 lookingDirection;


    private void Awake()
    {
        lookingDirection = FindAnyObjectByType<MovingPlayer>().AttackDirection;
        previewManager = FindAnyObjectByType<PreviewManager>();
    }
    public void PassTurn(int turnNumber)
    {
        remainingTurns--;
        if (remainingTurns == 0) { PrepareAttack(lookingDirection,tilesAffected); }
        if (remainingTurns < 0) { Attack(); }
    }

    private void Attack()
    {
        foreach (var tile in tilesAffected)
        {
            float x = tile.coordX * lookingDirection.x - tile.coordY * lookingDirection.y;
            float y = tile.coordX * lookingDirection.y - tile.coordY * lookingDirection.x;
            Vector3 attackPosition = new Vector3(x + transform.position.x, y + transform.position.y, 0);
            GameObject attack = Instantiate(attackHitbox, attackPosition, Quaternion.identity, transform);
            attack.GetComponent<EnemyAttackHitbox>().LifeDuration = 0.1f;
            attack.GetComponent<EnemyAttackHitbox>().Damage = tile.damagePoint;
        }
        Destroy(gameObject);
    }
    private void PrepareAttack(Vector3 lookingDirection, BaseDamageAbility.TileAffected[] tilesToAttack)
    {

        foreach (var tile in tilesToAttack)
        {
            float x = tile.coordX * lookingDirection.x - tile.coordY * lookingDirection.y;
            float y = tile.coordX * lookingDirection.y - tile.coordY * lookingDirection.x;
            BaseDamageAbility.TileAffected auxTile = new BaseDamageAbility.TileAffected();
            auxTile.coordX = x + transform.position.x;
            auxTile.coordY = y + transform.position.y;
            auxTile.coordZ = 0;
            auxTile.damagePoint = tile.damagePoint;
            previewManager.RegisterTile(tile, TypeTile);
        }
    }

    private void OnEnable()
    {
        LuckyNumberManager.onLuckyNumberModified += PassTurn;
    }

    private void OnDisable()
    {
        LuckyNumberManager.onLuckyNumberModified -= PassTurn;
    }

}
