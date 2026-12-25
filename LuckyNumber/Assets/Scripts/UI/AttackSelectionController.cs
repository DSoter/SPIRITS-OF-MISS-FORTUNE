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

    [Header("Attack Bar")]
    [SerializeField] private AttackBar attackBar;
    [SerializeField] private AttackBarFitter attackBarFitter;

    private void Start()
    {
        AudioManager.Instance.PlaySound("upgrade");
        attackBarFitter.Fit();
        CreateOptions();
        attackBar.Unfold();
    }

    private void CreateOptions()
    {
        // Solo se ofrecen turnos con hueco para otro ataque
        List<int> availableFaces = GameManager.Instance.characterAbilityManager.GetFacesWithRoom();
        if (availableFaces.Count == 0) return;

        for (int i = 0; i < numberOfOptions; i++)
        {
            Debug.Log("Trying to create attack option " + i);
            AttackOptionInfo optionCard = Instantiate(attackCard).GetComponent<AttackOptionInfo>();

            int index = Random.Range(0, attackPool.Count);
            BaseDamageAbility ability = attackPool[index]; // Obtiene un ataque aleatorio de la pool de attaques
            int face = availableFaces[Random.Range(0, availableFaces.Count)]; // Asigna al ataque un turno aleatorio

            optionCard.Initialize(ability, face); // Prepara la información de la card
            optionCard.transform.SetParent(options.transform, false);
            optionCard.Selected += attackBar.ShowPreview;
            optionCard.Deselected += attackBar.ClearPreview;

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
