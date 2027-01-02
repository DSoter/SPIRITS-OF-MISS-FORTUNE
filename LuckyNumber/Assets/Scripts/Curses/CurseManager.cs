using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Reparte las maldiciones entre pisos y les pasa los turnos. Las que tiene el jugador se guardan con los amuletos
public class CurseManager : MonoBehaviour
{
    [Tooltip("Las que pueden tocar entre pisos. No se repiten en la misma partida.")]
    [SerializeField] private CurseData[] pool;

    [Header("Golpe")]
    [SerializeField] private GameObject hitboxPrefab;
    [SerializeField, Min(0.05f)] private float hitDuration = 0.25f;

    [Header("Aviso al llegar al piso")]
    [SerializeField] private TMP_FontAsset font;
    [SerializeField] private Sprite frame;
    [SerializeField, Min(0f)] private float noticeSeconds = 4f;

    private CurseData unannounced;

    private static EnemiesManager Enemies => GameManager.Instance.enemiesManager;
    private static IEnumerable<Curse> Active => GameManager.Instance.amuletManager.GetAmulets().OfType<Curse>();

    private void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
    private void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

    public bool Has(CurseData curse) => Active.Any(active => active.Data == curse);

    // Depende de la semilla y del piso, como el resto de la partida
    public void CastRandomCurse()
    {
        List<CurseData> available = pool.Where(curse => !Has(curse)).ToList();
        if (available.Count == 0) { return; }

        Unity.Mathematics.Random random = GameManager.Instance.runManager.CreateRandom(RandomStream.Curse, Vector3.zero);
        unannounced = random.NextElement(available);
        Cast(unannounced);
    }

    public void Cast(CurseData curse) => GameManager.Instance.amuletManager.AddAmulet(curse);

    // Va después de los enemigos, así que se les puede atraer a las casillas marcadas
    public IEnumerator PassTurn()
    {
        foreach (Curse curse in Active.ToList())
        {
            // La escena final está fuera de la partida
            if (GameManager.Instance.IsInTransition || SceneManager.GetActiveScene().name == SceneNames.Final) { yield break; }
            yield return curse.PassTurn(this);
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Las escenas de selección y de pausa se cargan encima sin cambiar de piso
        if (mode != LoadSceneMode.Single || GameManager.Instance == null || GameManager.Instance.gameObject != gameObject) { return; }

        GameManager.Instance.amuletManager.CancelPrepared();
        if (unannounced == null) { return; }

        if (scene.name == SceneNames.Floor) { StartCoroutine(Announce(unannounced)); }
        unannounced = null;
    }

    private IEnumerator Announce(CurseData curse)
    {
        yield return null;    // La escena marca la transición en su primer frame
        while (GameManager.Instance.IsInTransition) { yield return null; }

        AmuletHUD hud = FindAnyObjectByType<AmuletHUD>();
        if (hud == null) { yield break; }

        CurseNotice notice = CurseNotice.Create(hud.GetComponentInParent<Canvas>().rootCanvas.transform, curse, font, frame);
        yield return new WaitForSeconds(noticeSeconds);
        if (notice != null) { notice.FadeOut(); }
    }

    // ---- Lo que usan las maldiciones ----

    public static Vector3 CellCenter(Vector2Int cell) => new Vector3(cell.x + 0.5f, cell.y + 0.5f, 0);

    public Vector2Int PlayerCell => Enemies.GetCell(Enemies.PlayerReference.transform.position);
    public Vector2Int PlayerDirection
    {
        get
        {
            Vector3 direction = Enemies.PlayerReference.AttackDirection;
            return new Vector2Int(Mathf.RoundToInt(direction.x), Mathf.RoundToInt(direction.y));
        }
    }

    public bool IsWall(Vector2Int cell) => Enemies.IsWallCell(cell);

    public bool IsFree(Vector2Int cell)
    {
        return cell != PlayerCell && !IsWall(cell) && !Enemies.IsPickupCell(cell) && Enemies.GetEnemyAt(cell) == null;
    }

    // Las que hay alrededor del jugador sin cruzar muros, para no salirse de la sala
    public IEnumerable<Vector2Int> FreeCells()
    {
        return AttackPatterns.Reachable(PlayerCell, 16, IsWall).Where(IsFree);
    }

    public void ShowPreview(IEnumerable<Vector2Int> cells, int damage)
    {
        foreach (Vector2Int cell in cells)
        {
            Vector3 center = CellCenter(cell);
            GameManager.Instance.previewManager.RegisterTile(new BaseDamageAbility.TileAffected
            {
                coordX = center.x,
                coordY = center.y,
                damagePoint = damage
            }, PreviewManager.TypeTile.CurseAttack);
        }
    }

    // Daña al jugador y a los enemigos que haya en la casilla. No se ve: lo que golpea es el dibujo de la maldición
    public void Hit(Vector2Int cell, int damage)
    {
        Transform parent = new GameObject("CurseStrike").transform;    // El golpe destruye a su padre al acabar
        CurseAttackHitbox hitbox = Instantiate(hitboxPrefab, CellCenter(cell), Quaternion.identity, parent).GetComponent<CurseAttackHitbox>();
        hitbox.LifeDuration = hitDuration;
        hitbox.Damage = damage;
    }

    // Hay que esperar a que acabe el último golpe, para que nadie entre después en la casilla y lo reciba
    public IEnumerator WaitForHits()
    {
        yield return new WaitForSeconds(hitDuration + 0.05f);
    }

    // Un dibujo suelto en una casilla, por encima de los personajes. Lo destruye quien lo pide
    public SpriteRenderer ShowSprite(Sprite sprite, Vector3 position, Color color)
    {
        SpriteRenderer reference = hitboxPrefab.GetComponent<SpriteRenderer>();
        SpriteRenderer image = new GameObject("CurseSprite").AddComponent<SpriteRenderer>();
        image.sharedMaterial = reference.sharedMaterial;
        image.sortingLayerID = reference.sortingLayerID;
        image.sortingOrder = reference.sortingOrder;
        image.sprite = sprite;
        image.color = color;
        image.transform.position = position;
        return image;
    }

    public void Summon(Enemy prefab, Vector2Int cell)
    {
        Enemies.AddEnemy(Instantiate(prefab, CellCenter(cell), Quaternion.identity));
    }

    public void StealKarma(int amount)
    {
        CharacterAbilityManager abilityManager = GameManager.Instance.characterAbilityManager;
        abilityManager.RemoveKarma(Mathf.Min(amount, abilityManager.Karma));
    }
}
