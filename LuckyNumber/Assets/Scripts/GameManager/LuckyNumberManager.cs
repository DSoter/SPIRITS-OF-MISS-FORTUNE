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
    public static event Action<int> onLuckyNumberModified;   // An attack is executed with this number
    public event Action<int> ActualFaceChanged;              // The relic moves on to this number
    public int NumberOfFaces {  get { return numberOfFaces; } }
    private const int InitialFace = 1;
    private int actualFace;
    public int ActualFace
    {
        get { return actualFace; }
        private set
        {
            actualFace = value;
            ActualFaceChanged?.Invoke(actualFace);
        }
    }

    private void Awake()
    {
        ResetCounter();
        if (numberDisplay == null)
        {
            numberDisplay = FindAnyObjectByType<LuckyNumberDisplay>();
        }
        numberDisplay.ChangeDisplayedNumber(actualFace);
        characterAbilityManager = FindAnyObjectByType<CharacterAbilityManager>();
        numberOfFaces = characterAbilityManager.GetNumberOfFaces();
    }

    public void ResetCounter()
    {
        ActualFace = InitialFace;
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

        onLuckyNumberModified?.Invoke(actualFace);
        yield return StartCoroutine(characterAbilityManager.ExecuteAbilities(actualFace, playerPosition, attackDirection));
        yield return StartCoroutine(GameManager.Instance.amuletManager.PlayerActed());
        yield return StartCoroutine(enemiesManager.DoEnemiesActions());
        yield return StartCoroutine(GameManager.Instance.curseManager.PassTurn());
        GameManager.Instance.amuletManager.EndTurn(playerScriptReference);



        characterAbilityManager.CalculatePreviewDamageAbilities(actualFace, playerPosition, attackDirection);
        ActualFace = actualFace % numberOfFaces + 1; // Pasa al siguiente turno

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

        yield return StartCoroutine(GameManager.Instance.amuletManager.PlayerActed());
        yield return (StartCoroutine(enemiesManager.DoEnemiesActions()));
        yield return StartCoroutine(GameManager.Instance.curseManager.PassTurn());
        GameManager.Instance.amuletManager.EndTurn(playerScriptReference);

        characterAbilityManager.CalculatePreviewDamageAbilities(actualFace, playerPosition, attackDirection);

        ActualFace = actualFace % numberOfFaces + 1;

        numberDisplay.ChangeDisplayedNumber(actualFace);

        playerScriptReference.isMoving = false;
    }
}
