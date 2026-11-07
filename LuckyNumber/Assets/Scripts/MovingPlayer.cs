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

    //Moving and looking logic
    private Vector2 lookingDirection;
    private Vector3 attackDirection;
    private bool isMoving;
    [SerializeField] float moveTime;

    //LuckyNumberManager
    [SerializeField] LuckyNumberManager luckyNumberManager;
    void Awake() {
        if(luckyNumberManager == null)
        {
            luckyNumberManager = FindAnyObjectByType<LuckyNumberManager>();
        }
        m_actions = new InputActions();
        m_player = m_actions.Player;
        m_player.MovePlayer.performed += OnMove;
        m_player.MovePlayer.canceled += OnMove;
       }
    public void OnMove (InputAction.CallbackContext context){
        if (context.performed)
        {
            if (isMoving) { return; }
            lookingDirection = context.ReadValue<Vector2>();
            TryToMove();
        }
    }
    private void TryToMove()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, lookingDirection,1);
        Debug.Log(lookingDirection);
        if (hit.collider != null){
            //se ha detectado algo a 1 o menos
            string tag = hit.collider.tag;
            Debug.Log("Se ha chocado con algo");
            if (tag == "Wall" || tag == "Enemy")
            {
                Debug.Log("Se ha intentado mover hacia un muro");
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
        
        Vector3 moveDirection = new Vector3(lookingDirection.x, lookingDirection.y, 0);
        attackDirection = moveDirection;
        transform.DOMove(transform.position + moveDirection, moveTime);

        yield return new WaitForSeconds(moveTime);
        DoLuckyNumberActions();
        isMoving = false;
    }
    private void DoLuckyNumberActions()
    {
        luckyNumberManager.UpdateNumber(transform.position,attackDirection);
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
