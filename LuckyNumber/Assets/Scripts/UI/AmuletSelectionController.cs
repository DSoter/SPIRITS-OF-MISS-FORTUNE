using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using Random = Unity.Mathematics.Random;

// Shared behaviour of the scenes that offer random amulets: the chest and the shop
public abstract class AmuletSelectionController : MonoBehaviour
{
    [SerializeField] private GameObject charmCard;

    [SerializeField] private List<AmuletData> amuletsPool;

    [SerializeField] private GameObject options;
    [SerializeField] private int numberOfOptions = 1;

    [SerializeField] private RefreshButton refreshButton;

    private List<AmuletData> offeredCharms = new();
    private int timesRefreshed;

    protected abstract void InitializeCard(GameObject card, AmuletData charm);

    private void OnEnable()
    {
        refreshButton.Refreshed += ReplaceOptions;
    }

    private void OnDisable()
    {
        refreshButton.Refreshed -= ReplaceOptions;
    }

    private void Start()
    {
        AudioManager.Instance.PlaySound("upgrade");
        CreateOptions();
    }

    public void ExitSelectionScene()
    {
        SceneManager.UnloadSceneAsync(gameObject.scene);
        Time.timeScale = 1.0f;
    }

    public void PlaySkipSound()
    {
        AudioManager.Instance.PlaySound("skip");
    }

    private void ReplaceOptions()
    {
        foreach (Transform card in options.transform)
        {
            Destroy(card.gameObject);
        }

        timesRefreshed++;
        CreateOptions();
    }

    private void CreateOptions()
    {
        offeredCharms = PickCharms();

        for (int i = 0; i < offeredCharms.Count; i++)
        {
            GameObject optionCard = Instantiate(charmCard);

            InitializeCard(optionCard, offeredCharms[i]);
            optionCard.transform.SetParent(options.transform, false);

            if (i == offeredCharms.Count / 2)    // The central card starts selected
            {
                EventSystem.current.SetSelectedGameObject(optionCard);
            }
        }
    }

    // Picks random amulets, never the same group that is already on offer
    private List<AmuletData> PickCharms()
    {
        Random random = GameManager.Instance.runManager.CreateSelectionRandom(timesRefreshed);
        List<AmuletData> availableCharms = GetAvailableCharms();
        List<AmuletData> charms;

        do
        {
            charms = DrawCharms(ref random, availableCharms);
        }
        while (availableCharms.Count > 1 && IsOffered(charms));

        return charms;
    }

    // Draws from the whole pool and skips what isn't available, so the health of the player changes the offer as little as possible
    private List<AmuletData> DrawCharms(ref Random random, List<AmuletData> availableCharms)
    {
        List<AmuletData> charms = new();

        while (charms.Count < numberOfOptions && availableCharms.Count > 0)
        {
            AmuletData charm = random.NextElement(amuletsPool);
            if (availableCharms.Contains(charm)) { charms.Add(charm); }
        }

        return charms;
    }

    private List<AmuletData> GetAvailableCharms()
    {
        CharacterAbilityManager character = GameManager.Instance.characterAbilityManager;
        bool isHealthFull = character.ActualHealth == character.MaxHealth;

        return amuletsPool.Skip(isHealthFull ? 1 : 0).ToList();    // The first amulet, the clover, only heals
    }

    // Compares the amulets regardless of their order
    private bool IsOffered(List<AmuletData> charms)
    {
        return charms.Count == offeredCharms.Count
            && charms.All(charm => charms.Count(other => other == charm) == offeredCharms.Count(other => other == charm));
    }
}
