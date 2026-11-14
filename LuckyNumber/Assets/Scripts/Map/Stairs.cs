using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class Stairs : MonoBehaviour
{
    [SerializeField] int targetLevel;

    public UnityEvent<int> onStairsInteracted;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            onStairsInteracted?.Invoke(targetLevel);
            AudioManager.Instance.PlaySound("stairs");
        }
    }

}
