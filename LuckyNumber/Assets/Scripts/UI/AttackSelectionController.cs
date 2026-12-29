using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using Random = Unity.Mathematics.Random;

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

        Random random = GameManager.Instance.runManager.CreateSelectionRandom();

        for (int i = 0; i < numberOfOptions; i++)
        {
            Debug.Log("Trying to create attack option " + i);
            AttackOptionInfo optionCard = Instantiate(attackCard).GetComponent<AttackOptionInfo>();

            BaseDamageAbility ability = random.NextElement(attackPool); // Obtiene un ataque aleatorio de la pool de attaques
            int face = random.NextElement(availableFaces); // Asigna al ataque un turno aleatorio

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
