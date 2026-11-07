using UnityEngine;

public class LuckyNumberManager : MonoBehaviour
{
    [SerializeField] LuckyNumberDisplay numberDisplay;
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
        numberOfFaces = transform.GetComponent<CharacterAbilityManager>().GetNumberOfFaces();
    }

    public void UpdateNumber() { 
        if (actualFace < numberOfFaces)
        {
            actualFace++;
        }
        else
        {
            actualFace = 1;
        }
        numberDisplay.ChangeDisplayedNumber(actualFace);
        ExecutePlayerAbilities(actualFace);
        DoEnemiesActions();
    }

    private void ExecutePlayerAbilities(int actualFace)
    {
        //toda la logica de que el jugador haga sus cosos en este script u otro
    }
    private void DoEnemiesActions()
    {
        //llamar al gestor de enemigos para que ejecute la accion de todos los enemigos
    }
}
