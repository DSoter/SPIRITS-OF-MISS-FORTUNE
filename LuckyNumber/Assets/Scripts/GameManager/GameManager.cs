using UnityEngine;

[DefaultExecutionOrder(-100)]    // Before the objects of the scene look for its managers
public class GameManager : Singleton<GameManager>
{
    [HideInInspector] public CharacterAbilityManager characterAbilityManager;
    [HideInInspector] public LuckyNumberManager luckyNumberManager;
    [HideInInspector] public EnemiesManager enemiesManager;
    [HideInInspector] public PoolingManager poolingManager;
    [HideInInspector] public PreviewManager previewManager;

    [HideInInspector] public AmuletManager amuletManager;
    [HideInInspector] public RunManager runManager;
    [HideInInspector] public CurseManager curseManager;

    // While it is true the player can neither act nor take damage
    public bool IsInTransition { get; private set; }

    public override void Awake()
    {
        base.Awake();

        if (Instance != this)
        {
            gameObject.SetActive(false);    // The copy of the scene is destroyed later, and nobody has to find it until then
            return;
        }

        characterAbilityManager = GetComponent<CharacterAbilityManager>();
        luckyNumberManager = GetComponent<LuckyNumberManager>();
        enemiesManager = GetComponent<EnemiesManager>();
        poolingManager = GetComponent<PoolingManager>();
        previewManager = GetComponent<PreviewManager>();
        amuletManager = GetComponent<AmuletManager>();
        runManager = GetComponent<RunManager>();
        curseManager = GetComponent<CurseManager>();

        runManager.StartNewRun();
    }

    // It lasts until a level is fully revealed, so it also covers the change of scene
    public void BeginTransition()
    {
        IsInTransition = true;
    }

    public void EndTransition()
    {
        IsInTransition = false;
    }

    public void ResetProgress()
    {
        characterAbilityManager.Reset();
        amuletManager.ClearAll();
        luckyNumberManager.ResetCounter();
        runManager.StartNewRun();
    }

}
