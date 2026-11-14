using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class AttackSelectionController : MonoBehaviour
{
    [SerializeField] private GameObject attackCard;

    [SerializeField] private List<BaseDamageAbility> attackPool;

    [SerializeField] private GameObject options;

    [SerializeField] private int numberOfOptions = 3;

    private void Start()
    {
        AudioManager.Instance.PlaySound("upgrade");

        for (int i = 0; i < numberOfOptions; i++)
        {
            Debug.Log("Trying to create attack option " + i);
            AttackOptionInfo optionCard = Instantiate(attackCard).GetComponent<AttackOptionInfo>();

            int index = Random.Range(0, attackPool.Count);
            BaseDamageAbility ability = attackPool[index]; // Obtiene un ataque aleatorio de la pool de attaques
            Debug.Log(GameManager.Instance.luckyNumberManager.NumberOfFaces);
            int face = Random.Range(1, GameManager.Instance.luckyNumberManager.NumberOfFaces + 1); // Asigna un turno aleatorio al ataque

            optionCard.Initialize(ability, face); // Prepara la información de la card
            optionCard.transform.SetParent(options.transform, false);

            if (i == numberOfOptions / 2)
            {
                EventSystem.current.SetSelectedGameObject(optionCard.gameObject); // Inicialmente focusea la card central
            }
        }
    }

    public void ExitSelectionScene()
    {
        SceneManager.UnloadSceneAsync("Attack_Selection");
        Time.timeScale = 1.0f;
    }

    public void PlaySkipSound()
    {
        AudioManager.Instance.PlaySound("skip");
    }

}
