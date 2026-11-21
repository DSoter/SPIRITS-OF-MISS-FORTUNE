using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
public class MovingPlayer : MonoBehaviour 
{

    //System imputs
    private InputActions m_actions;
    private InputActions.PlayerActions m_player;
    private PreviewManager previewManager;
    private EnemiesManager enemiesManager;

    private CharacterAbilityManager characterAbilityManager;
    //Moving and looking logic
    private Vector2 lookingDirection;
    private Vector3 attackDirection; 
    public Vector3 AttackDirection { get { return attackDirection; } set {  attackDirection = value; } }

    public bool isMoving;
    private bool moveButtonIsPushed;

    private List<ActionItem> inputBuffer = new List<ActionItem>();  //The input buffer
    private bool actionAllowed;  //set to true whenever we want to process actions from the input buffer, set to false when an action has to wait in the buffer

    [SerializeField] float moveTime;

    //LuckyNumberManager
    [SerializeField] LuckyNumberManager luckyNumberManager;
    void Awake() {
        if(luckyNumberManager == null)
        {
            luckyNumberManager = FindAnyObjectByType<LuckyNumberManager>();
        }
        previewManager = FindAnyObjectByType<PreviewManager>();
        characterAbilityManager = FindAnyObjectByType<CharacterAbilityManager>();
        enemiesManager = FindAnyObjectByType<EnemiesManager>();
        enemiesManager.PlayerReference = this;
        m_actions = new InputActions();
        m_player = m_actions.Player;
        m_player.MovePlayer.performed += OnMove;
        m_player.MovePlayer.canceled += OnMove;
        m_player.Attack.performed += OnAttack;
        m_player.Attack.canceled += OnAttack;
        SpawnShieldIfNeeded();
    }
    private void Start()
    {
        enemiesManager = FindAnyObjectByType<EnemiesManager>();
        enemiesManager.PlayerReference = this;
    }
    private void Update()
    {
        if (moveButtonIsPushed){
            if (!isMoving)
            {
                TryToMove();
            }
        }
        if (!isMoving)
        {
            tryBufferedAction();
        }
    }
    public void OnMove (InputAction.CallbackContext context){
        if (context.performed)
        {
            if(enemiesManager != null)
            {
                enemiesManager = FindAnyObjectByType<EnemiesManager>();
                enemiesManager.PlayerReference = this;
            }
            lookingDirection = context.ReadValue<Vector2>();

            if (lookingDirection.x != 0 && lookingDirection.y != 0) { return; } // Si se intenta mover en diagonal, ignorar
            
           
            if (isMoving) {
                inputBuffer.Add(new ActionItem(ActionItem.InputAction.Move, Time.time, lookingDirection));
                return; 
            }

            //lookingDirection = context.ReadValue<Vector2>();
            

            moveButtonIsPushed = true;
            //TryToMove();
        }
        if (context.canceled) {
            moveButtonIsPushed= false;
        }

    }

    private void tryBufferedAction()
    {
        if (inputBuffer.Count > 0)
        {
            foreach (ActionItem ai in inputBuffer.ToArray())  //Using ToArray so we iterate a copy of the list rather than the actual list, since we will be modifying the list in the loop
            {
                inputBuffer.Remove(ai);  //Remove it from the buffer
                if (ai.CheckIfValid())
                {
                    //Means the action is still within the allowed time, so we do the action and then break from processing more of the buffer
                    doAction(ai);
                    break;  //We probably only want to do 1 action at a time, so we just break here and don't process the rest of the inputBuffer
                }
            }
        }
    }

    private void doAction(ActionItem ai)
    {
        if(ai.Action == ActionItem.InputAction.Move)
        {
            lookingDirection = ai.DirectionAction;
            TryToMove();
        }
    }
    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (isMoving) { return; }
            if (previewManager.WillAttack() == false) { return; }
            previewManager.CleanLastPreview();
            DoLuckyNumberActions();
        }
    }
    private void TryToMove()
    {
        if (lookingDirection.x != 0 && lookingDirection.y != 0) { return; } // Si se intenta mover en diagonal, ignorar
        RaycastHit2D hit = Physics2D.Raycast(transform.position + (new Vector3(lookingDirection.x * 0.9f, lookingDirection.y*0.9f,0)), lookingDirection,0.2f);
        if (hit.collider != null){
            //se ha detectado algo a 1 o menos
            string tag = hit.collider.tag;
            if (tag == "Wall" || tag == "Enemy")
            {
                Debug.Log("Se ha intentado mover hacia un muro o enemigo");
            }
            else
            { 
                isMoving = true;
                StartCoroutine(MovePlayerAndWait());
            }
        }
        else
        {
            isMoving = true;
            StartCoroutine(MovePlayerAndWait());
        }
        
    }
    private IEnumerator MovePlayerAndWait()
    {
        if (previewManager == null)
        {
            luckyNumberManager = FindAnyObjectByType<LuckyNumberManager>();
            previewManager = FindAnyObjectByType<PreviewManager>();
        }
        previewManager.CleanLastPreview();
        AudioManager.Instance.PlaySound("step");

        
        isMoving = true;
        Vector3 moveDirection = new Vector3(lookingDirection.x, lookingDirection.y, 0);
        attackDirection = moveDirection;
        transform.DOMove(transform.position + moveDirection, moveTime);
        yield return new WaitForSeconds(moveTime);
        MoveWithoutAttack(transform, attackDirection);
    }
    private void MoveWithoutAttack(Transform transform, Vector3 attackDirection)
    {
        if (luckyNumberManager == null)
        {
            luckyNumberManager = FindAnyObjectByType<LuckyNumberManager>();
            previewManager = FindAnyObjectByType<PreviewManager>();
            enemiesManager = FindAnyObjectByType<EnemiesManager>();
        }
        //previewManager.CleanLastPreview();
        StartCoroutine(luckyNumberManager.UpdateNumberWithoutAttack(transform, attackDirection));
    }
    private void DoLuckyNumberActions()
    {
        if (luckyNumberManager == null)
        {
            luckyNumberManager = FindAnyObjectByType<LuckyNumberManager>();
            previewManager = FindAnyObjectByType<PreviewManager>();
        }
        StartCoroutine(luckyNumberManager.UpdateNumber(transform,attackDirection));
    }
    private void SpawnShieldIfNeeded()
    {
        characterAbilityManager.RefreshShield();
    }
    private void OnEnable()
    {
        m_player.Enable();
    }
    private void OnDisable()
    {
        m_player.Disable();
    }

    //mover la camara a la vez
}
