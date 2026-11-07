using UnityEngine;

public class LuckyNumberManager : MonoBehaviour
{
    [SerializeField] LuckyNumberDisplay numberDisplay;
    [SerializeField] CharacterAbilityManager characterAbilityManager;
    private int numberOfFaces;
    private int actualFace;

    private void Awake()
    {
        actualFace = 1;
        if (numberDisplay == null)
        {
            numberDisplay = FindAnyObjectByType<LuckyNumberDisplay>();
        }
        numberDisplay.ChangeDisplayedNumber(actualFace);
        characterAbilityManager = FindAnyObjectByType<CharacterAbilityManager>();
        numberOfFaces = characterAbilityManager.GetNumberOfFaces();
    }

    public void UpdateNumber(Vector3 playerPosition, Vector3 attackDirection) { 
        if (actualFace < numberOfFaces)
        {
            actualFace++;
        }
        else
        {
            actualFace = 1;
        }
        numberDisplay.ChangeDisplayedNumber(actualFace);
        ExecutePlayerAbilities(actualFace, playerPosition, attackDirection);
        DoEnemiesActions();
    }

    private void ExecutePlayerAbilities(int actualFace, Vector3 playerPosition, Vector3 attackDirection)
    {
        StartCoroutine(characterAbilityManager.ExecuteAbilities(actualFace, playerPosition, attackDirection));
    }
    private void DoEnemiesActions()
    {
        //llamar al gestor de enemigos para que ejecute la accion de todos los enemigos
    }
}
