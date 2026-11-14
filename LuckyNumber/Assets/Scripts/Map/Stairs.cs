using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class Stairs : MonoBehaviour
{
    [SerializeField] int targetLevel;
    private bool playerEntered = false;

    public UnityEvent<int> onStairsInteracted;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !playerEntered)
        {
            playerEntered = true;
            onStairsInteracted?.Invoke(targetLevel);
            AudioManager.Instance.PlaySound("stairs");
        }
    }

}
