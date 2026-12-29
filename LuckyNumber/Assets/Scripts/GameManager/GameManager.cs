using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    [HideInInspector] public CharacterAbilityManager characterAbilityManager;
    [HideInInspector] public LuckyNumberManager luckyNumberManager;
    [HideInInspector] public EnemiesManager enemiesManager;
    [HideInInspector] public PoolingManager poolingManager;
    [HideInInspector] public PreviewManager previewManager;

    [HideInInspector] public AmuletManager amuletManager;
    [HideInInspector] public RunManager runManager;

    // While it is true the player can neither act nor take damage
    public bool IsInTransition { get; private set; }

    public override void Awake()
    {
        base.Awake();

        characterAbilityManager = GetComponent<CharacterAbilityManager>();
        luckyNumberManager = GetComponent<LuckyNumberManager>();
        enemiesManager = GetComponent<EnemiesManager>();
        poolingManager = GetComponent<PoolingManager>();
        previewManager = GetComponent<PreviewManager>();
        amuletManager = GetComponent<AmuletManager>();
        runManager = GetComponent<RunManager>();

        if (Instance == this) { runManager.StartNewRun(); }    // The copies of other scenes are destroyed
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
