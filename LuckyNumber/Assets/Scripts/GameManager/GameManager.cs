using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    [HideInInspector] public CharacterAbilityManager characterAbilityManager;
    [HideInInspector] public LuckyNumberManager luckyNumberManager;
    [HideInInspector] public EnemiesManager enemiesManager;
    [HideInInspector] public PoolingManager poolingManager;
    [HideInInspector] public PreviewManager previewManager;

    private void Start()
    {
        characterAbilityManager = GetComponent<CharacterAbilityManager>();
        luckyNumberManager = GetComponent<LuckyNumberManager>();
        enemiesManager = GetComponent<EnemiesManager>();
        poolingManager = GetComponent<PoolingManager>();
        previewManager = GetComponent<PreviewManager>();
    }

}
