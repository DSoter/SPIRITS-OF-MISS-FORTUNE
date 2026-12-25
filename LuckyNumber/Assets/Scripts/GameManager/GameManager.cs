using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    [HideInInspector] public CharacterAbilityManager characterAbilityManager;
    [HideInInspector] public LuckyNumberManager luckyNumberManager;
    [HideInInspector] public EnemiesManager enemiesManager;
    [HideInInspector] public PoolingManager poolingManager;
    [HideInInspector] public PreviewManager previewManager;

    [HideInInspector] public AmuletManager amuletManager;

    public override void Awake()
    {
        base.Awake();

        characterAbilityManager = GetComponent<CharacterAbilityManager>();
        luckyNumberManager = GetComponent<LuckyNumberManager>();
        enemiesManager = GetComponent<EnemiesManager>();
        poolingManager = GetComponent<PoolingManager>();
        previewManager = GetComponent<PreviewManager>();
        amuletManager = GetComponent<AmuletManager>();
    }
    public void ResetProgress()
    {
        characterAbilityManager.Reset();
        amuletManager.ClearAll();
        luckyNumberManager.ResetCounter();
    }

}
