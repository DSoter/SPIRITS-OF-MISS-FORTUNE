using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class ShopOptionsController : MonoBehaviour
{
    [SerializeField] private GameObject charmCard;

    [SerializeField] private List<AmuletData> amuletsPool;

    [SerializeField] private GameObject options;
    [SerializeField] int numberOfOptions = 1;

    [SerializeField] int itemsPrice = 30;

    private void Start()
    {
        AudioManager.Instance.PlaySound("upgrade");

        int low = 0;
        if (GameManager.Instance.characterAbilityManager.ActualHealth == GameManager.Instance.characterAbilityManager.MaxHealth) { low = 1; } // Si la vida está al maximo, excluir Trebol

        for (int i = 0; i < numberOfOptions; i++)
        {
            Debug.Log("Trying to creat lucky charm option " + i);
            ShopOptionInfo optionCard = Instantiate(charmCard).GetComponent<ShopOptionInfo>();

            int index = Random.Range(low, amuletsPool.Count);
            AmuletData charm = amuletsPool[index]; // Obtiene un amuleto aleatorio de la pool de amuletos

            optionCard.Initialize(charm, itemsPrice); // Prepara la información de la card
            optionCard.transform.SetParent(options.transform, false);

            if (i == numberOfOptions / 2)    // Inicialmente selecciona la card central
            {
                EventSystem.current.SetSelectedGameObject(optionCard.gameObject);
            }
        }
    }

    public void ExitSelectionScene()
    {
        SceneManager.UnloadSceneAsync("Shop_Scene");
        Time.timeScale = 1.0f;
    }
    public void PlaySkipSound()
    {
        AudioManager.Instance.PlaySound("skip");
    }
}
