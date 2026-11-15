using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using DG.Tweening;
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
    public void OnMove (InputAction.CallbackContext context){
        if (context.performed)
        {
            if(enemiesManager != null)
            {
                enemiesManager = FindAnyObjectByType<EnemiesManager>();
                enemiesManager.PlayerReference = this;
            }
            if (isMoving) { return; }

            lookingDirection = context.ReadValue<Vector2>();
            if (lookingDirection.x != 0 && lookingDirection.y != 0) { return; } // Si se intenta mover en diagonal, ignorar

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
