using System.Collections;
using UnityEngine;

public class LuckyNumberManager : MonoBehaviour
{
    [SerializeField] LuckyNumberDisplay numberDisplay;
    [SerializeField] CharacterAbilityManager characterAbilityManager;
    [SerializeField] EnemiesManager enemiesManager;
    private MovingPlayer playerScriptReference;
    private int numberOfFaces;
    public int NumberOfFaces {  get { return numberOfFaces; } }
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

    public IEnumerator UpdateNumber(Transform playerTransform, Vector3 attackDirection) {
        Vector3 playerPosition = playerTransform.position;
        if (playerScriptReference == null) {
            playerScriptReference = playerTransform.gameObject.GetComponent<MovingPlayer>();
        }
        playerScriptReference.isMoving = true;

        //if (actualFace < numberOfFaces)
        //{
        //    actualFace++;
        //}
        //else
        //{
        //    actualFace = 1;
        //}
        actualFace = actualFace % numberOfFaces + 1; // Pasa al siguiente turno

        numberDisplay.ChangeDisplayedNumber(actualFace);
        yield return StartCoroutine(characterAbilityManager.ExecuteAbilities(actualFace, playerPosition, attackDirection));
        yield return StartCoroutine(enemiesManager.DoEnemiesActions());

        characterAbilityManager.CalculatePreviewDamageAbilities(actualFace, playerPosition, attackDirection);

        playerScriptReference.isMoving = false;
    }
    public IEnumerator UpdateNumberWithoutAttack(Transform playerTransform, Vector3 attackDirection)
    {
        Vector3 playerPosition = playerTransform.position;
        if (playerScriptReference == null)
        {
            playerScriptReference = playerTransform.gameObject.GetComponent<MovingPlayer>();
        }
        playerScriptReference.isMoving = true;
        if (actualFace < numberOfFaces)
        {
            actualFace++;
        }
        else
        {
            actualFace = 1;
        }
        numberDisplay.ChangeDisplayedNumber(actualFace);
        yield return (StartCoroutine(enemiesManager.DoEnemiesActions()));

        characterAbilityManager.CalculatePreviewDamageAbilities(actualFace, playerPosition, attackDirection);

        playerScriptReference.isMoving = false;
    }
}
