using System;
using System.Collections;
using UnityEngine;

public class LuckyNumberManager : MonoBehaviour
{
    [SerializeField] LuckyNumberDisplay numberDisplay;
    [SerializeField] CharacterAbilityManager characterAbilityManager;
    [SerializeField] EnemiesManager enemiesManager;
    [SerializeField] AmuletManager amuletManager;
    private MovingPlayer playerScriptReference;
    private int numberOfFaces;
    public static event Action<int> onLuckyNumberModified;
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
        if (numberDisplay == null)
        {
            numberDisplay = FindAnyObjectByType<LuckyNumberDisplay>();
        }
        

        Vector3 playerPosition = playerTransform.position;
        if (playerScriptReference == null) {
            playerScriptReference = playerTransform.gameObject.GetComponent<MovingPlayer>();
        }
        if (enemiesManager == null)
        {
            enemiesManager = FindAnyObjectByType<EnemiesManager>();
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

        yield return StartCoroutine(amuletManager.ChangeNumber(actualFace));
        onLuckyNumberModified?.Invoke(actualFace);
        yield return StartCoroutine(characterAbilityManager.ExecuteAbilities(actualFace, playerPosition, attackDirection));
        yield return StartCoroutine(enemiesManager.DoEnemiesActions());



        characterAbilityManager.CalculatePreviewDamageAbilities(actualFace, playerPosition, attackDirection);
        actualFace = actualFace % numberOfFaces + 1; // Pasa al siguiente turno

        numberDisplay.ChangeDisplayedNumber(actualFace);

        playerScriptReference.isMoving = false;
    }
    public IEnumerator UpdateNumberWithoutAttack(Transform playerTransform, Vector3 attackDirection)
    {
        if (numberDisplay == null)
        {
            numberDisplay = FindAnyObjectByType<LuckyNumberDisplay>();
        }
        Vector3 playerPosition = playerTransform.position;
        if (playerScriptReference == null)
        {
            playerScriptReference = playerTransform.gameObject.GetComponent<MovingPlayer>();
        }
        if (enemiesManager == null)
        {
            enemiesManager = FindAnyObjectByType<EnemiesManager>();
        }
        playerScriptReference.isMoving = true;

        yield return StartCoroutine(amuletManager.ChangeNumber(actualFace));

        yield return (StartCoroutine(enemiesManager.DoEnemiesActions()));

        characterAbilityManager.CalculatePreviewDamageAbilities(actualFace, playerPosition, attackDirection);

        actualFace = actualFace % numberOfFaces + 1;

        numberDisplay.ChangeDisplayedNumber(actualFace);

        playerScriptReference.isMoving = false;
    }
}
