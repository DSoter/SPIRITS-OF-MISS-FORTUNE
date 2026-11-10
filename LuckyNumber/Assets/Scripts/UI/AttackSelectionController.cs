using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AttackSelectionController : MonoBehaviour
{
    [SerializeField] private GameObject attackCard;

    [SerializeField] private List<BaseDamageAbility> attackPool;

    [SerializeField] private GameObject options;

    private void Start()
    {
        for (int i = 0; i < 3; i++)
        {
            Debug.Log("Trying to create attack option " + i);
            AttackOptionInfo optionCard = Instantiate(attackCard).GetComponent<AttackOptionInfo>();

            int index = Random.Range(0, attackPool.Count);
            BaseDamageAbility ability = attackPool[index]; // Obtiene un ataque aleatorio de la pool de attaques
            Debug.Log(GameManager.Instance.luckyNumberManager.NumberOfFaces);
            int face = Random.Range(1, GameManager.Instance.luckyNumberManager.NumberOfFaces + 1); // Asigna un turno aleatorio al ataque

            optionCard.Initialize(ability, face); // Prepara la información de la card
            optionCard.transform.SetParent(options.transform, false);
        }
    }

    public void ExitSelectionScene()
    {
        SceneManager.UnloadSceneAsync("Attack_Selection");
        Time.timeScale = 1.0f;
    }

}
