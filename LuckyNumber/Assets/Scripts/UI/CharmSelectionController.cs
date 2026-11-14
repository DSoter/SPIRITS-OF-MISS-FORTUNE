using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class CharmSelectionController : MonoBehaviour
{
    [SerializeField] private GameObject charmCard;

    [SerializeField] private List<CharmInfo> charmsPool;

    [SerializeField] private GameObject options;
    [SerializeField] int numberOfOptions = 1;

    private void Start()
    {
        AudioManager.Instance.PlaySound("upgrade");

        int low = 0;
        if(GameManager.Instance.characterAbilityManager.ActualHealth == GameManager.Instance.characterAbilityManager.MaxHealth) { low = 1; } // Si la vida está al maximo, excluir Trebol

        for (int i = 0; i < numberOfOptions; i++)
        {
            Debug.Log("Trying to creat lucky charm option " + i);
            CharmOptionInfo optionCard = Instantiate(charmCard).GetComponent<CharmOptionInfo>();

            int index = Random.Range(low, charmsPool.Count);
            CharmInfo charm = charmsPool[index]; // Obtiene un amuleto aleatorio de la pool de amuletos

            optionCard.Initialize(charm); // Prepara la información de la card
            optionCard.transform.SetParent(options.transform, false);

            if(i == numberOfOptions / 2)
            {
                EventSystem.current.SetSelectedGameObject(optionCard.gameObject);
            }
        }
    }

    public void ExitSelectionScene()
    {
        SceneManager.UnloadSceneAsync("Charm_Selection");
        Time.timeScale = 1.0f;
    }
    public void PlaySkipSound()
    {
        AudioManager.Instance.PlaySound("skip");
    }
}
