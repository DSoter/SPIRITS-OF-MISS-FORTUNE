using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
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
    private Vector3 attackDirection = Vector3.down;     // The sprite faces the camera
    public Vector3 AttackDirection
    {
        get { return attackDirection; }
        private set
        {
            if (value == attackDirection) { return; }

            attackDirection = value;
            AttackDirectionChanged?.Invoke(attackDirection);
        }
    }
    public event Action<Vector3> AttackDirectionChanged;

    public bool isMoving;
    private bool countsPlayTime;    // The final scene is after the run
    private bool moveButtonIsPushed;
    private bool isNewPress;    // Only a new press can turn the player, so holding a key never spends turns

    private List<ActionItem> inputBuffer = new List<ActionItem>();  //The input buffer
    private bool actionAllowed;  //set to true whenever we want to process actions from the input buffer, set to false when an action has to wait in the buffer

    [SerializeField] float moveTime;
    [Tooltip("Seconds the rest of the turn waits after the player turns on the same tile.")]
    [SerializeField, Min(0f)] private float turnTime = 0.3f;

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
        SpawnShieldIfNeeded();
    }
    private void Start()
    {
        enemiesManager = FindAnyObjectByType<EnemiesManager>();
        enemiesManager.PlayerReference = this;
        countsPlayTime = gameObject.scene.name != SceneNames.Final;
    }
    private void Update()
    {
        if (countsPlayTime && !PauseSystem.IsPaused) { GameManager.Instance.runManager.AddPlayTime(Time.unscaledDeltaTime); }
        if (PauseSystem.BlocksInput) { return; }
        if (GameManager.Instance.IsInTransition) { return; }

        if (!isMoving && m_player.Attack.WasPerformedThisFrame())
        {
            TryToAttackOrWait();
        }
        if (moveButtonIsPushed){
            if (!isMoving)
            {
                TryToMove();
            }
        }
        if (!isMoving)
        {
            TryBufferedAction();
        }
    }
    public void OnMove (InputAction.CallbackContext context){
        if (context.performed && PauseSystem.BlocksInput) { return; }
        if (context.performed)
        {
            if(enemiesManager != null)
            {
                enemiesManager = FindAnyObjectByType<EnemiesManager>();
                enemiesManager.PlayerReference = this;
            }
            lookingDirection = context.ReadValue<Vector2>();

            if (lookingDirection.x != 0 && lookingDirection.y != 0) { return; } // Si se intenta mover en diagonal, ignorar

            moveButtonIsPushed = true;
            isNewPress = true;

            if (isMoving) {
                inputBuffer.Add(new ActionItem(ActionItem.InputAction.Move, Time.time, lookingDirection));
                return; 
            }

        }
        if (context.canceled) {
            moveButtonIsPushed= false;
            isNewPress = false;
        }

    }

    private void TryBufferedAction()
    {
        if (inputBuffer.Count > 0)
        {
            foreach (ActionItem ai in inputBuffer.ToArray())  //Using ToArray so we iterate a copy of the list rather than the actual list, since we will be modifying the list in the loop
            {
                inputBuffer.Remove(ai);  //Remove it from the buffer
                if (ai.CheckIfValid())
                {
                    //Means the action is still within the allowed time, so we do the action and then break from processing more of the buffer
                    DoAction(ai);
                    break;  //We probably only want to do 1 action at a time, so we just break here and don't process the rest of the inputBuffer
                }
            }
        }
    }

    private void DoAction(ActionItem ai)
    {
        if(ai.Action == ActionItem.InputAction.Move)
        {
            lookingDirection = ai.DirectionAction;
            isNewPress = true;
            TryToMove();
        }
    }
    private void TryToAttackOrWait()
    {
        if (IsClickingUI()) { return; }

        FindMissingManagers();
        ClearPreview();

        bool hasAttack = characterAbilityManager.GetAttacksForFace(luckyNumberManager.ActualFace).Any();
        StartCoroutine(hasAttack
            ? luckyNumberManager.UpdateNumber(transform, AttackDirection)
            : luckyNumberManager.UpdateNumberWithoutAttack(transform, AttackDirection));
    }
    private bool IsClickingUI()
    {
        bool isClicking = Pointer.current != null && Pointer.current.press.wasPressedThisFrame;
        return isClicking && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }
    private void TryToMove()
    {
        if (lookingDirection.x != 0 && lookingDirection.y != 0) { return; } // Si se intenta mover en diagonal, ignorar

        bool canTurn = isNewPress;
        isNewPress = false;

        if (!IsBlocked(lookingDirection))
        {
            StartCoroutine(MovePlayerAndWait());
        }
        else if (canTurn && (Vector3)lookingDirection != AttackDirection)
        {
            StartCoroutine(TurnPlayerAndWait());
        }
    }
    private bool IsBlocked(Vector3 direction)
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position + direction * 0.9f, direction, 0.2f);
        return hit.collider != null && (hit.collider.CompareTag("Wall") || hit.collider.CompareTag("Enemy"));
    }
    private IEnumerator MovePlayerAndWait()
    {
        FaceLookingDirection();
        AudioManager.Instance.PlaySound("step");
        transform.DOMove(transform.position + AttackDirection, moveTime);
        yield return WaitAndSpendTurn(moveTime);
    }
    private IEnumerator TurnPlayerAndWait()
    {
        FaceLookingDirection();
        yield return WaitAndSpendTurn(turnTime);
    }
    private void FaceLookingDirection()
    {
        isMoving = true;
        FindMissingManagers();
        ClearPreview();
        AttackDirection = lookingDirection;
    }
    private IEnumerator WaitAndSpendTurn(float delay)
    {
        yield return new WaitForSeconds(delay);

        FindMissingManagers();
        yield return luckyNumberManager.UpdateNumberWithoutAttack(transform, AttackDirection);
    }
    private void ClearPreview()
    {
        previewManager.CanPreview = false;
        previewManager.CleanLastPreview();
    }
    private void FindMissingManagers()
    {
        if (luckyNumberManager == null) { luckyNumberManager = FindAnyObjectByType<LuckyNumberManager>(); }
        if (previewManager == null) { previewManager = FindAnyObjectByType<PreviewManager>(); }
        if (characterAbilityManager == null) { characterAbilityManager = FindAnyObjectByType<CharacterAbilityManager>(); }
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
