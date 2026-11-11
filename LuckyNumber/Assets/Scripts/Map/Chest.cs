using UnityEngine;
using UnityEngine.SceneManagement;

public class Chest : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.CompareTag("Player"))
        {
            Time.timeScale = 0f;

            Debug.Log("LOADING LUCKY CHARM SELECTION");
            SceneManager.LoadSceneAsync("Charm_Selection", LoadSceneMode.Additive);

            Destroy(gameObject);
        }
    }
}