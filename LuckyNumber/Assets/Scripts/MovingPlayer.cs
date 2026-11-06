using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
public class MovingPlayer : MonoBehaviour
{
    [SerializeField] int movingDistance;

    //System imputs
    private InputActions m_actions;
    private InputActions.PlayerActions m_player;

    //Moving and looking logic
    private Vector2 lookingDirection;
    private bool movingTowardsAWall;
    private Vector2 newPosition;

    //RayCast
    RaycastHit hitData;
    void Awake() {
        m_actions = new InputActions();
        m_player = m_actions.Player;
        m_player.MovePlayer.performed += OnMove;
        m_player.MovePlayer.canceled += OnMove;
       }
    public void OnMove (InputAction.CallbackContext context){
        if (context.performed)
        {
            lookingDirection = context.ReadValue<Vector2>();
            TryToMove();
        }
    }
    private void TryToMove()
    {
        Ray ray = new Ray(transform.position, lookingDirection);

        if (Physics.Raycast(ray, out hitData, 1)){
            //se ha detectado algo a 1 o menos
            string tag = hitData.collider.tag;
            if (tag == "Wall" || tag == "Enemy")
            {
                Debug.Log("Se ha intentado mover hacia un muro");
            }
            else
            {
                StartCoroutine(MovePlayerAndWait());
            }
        }
        else
        {
            StartCoroutine(MovePlayerAndWait());
        }
        
    }
    private IEnumerator MovePlayerAndWait()
    {


        yield return new WaitForSeconds(0.3f);
        DoLuckyNumberActions();

    }
    private void DoLuckyNumberActions()
    {

    }
    private void OnEnable()
    {
        m_player.Enable();
    }
    private void OnDisable()
    {
        m_player.Disable();
    }
}
