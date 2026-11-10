using UnityEngine;
using UnityEngine.SceneManagement;

public class Altar : MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("LOADING ATTACK SELECTION");

        if (collision.gameObject.CompareTag("Player"))
        {
            Time.timeScale = 0f;

            SceneManager.LoadSceneAsync("Attack_Selection", LoadSceneMode.Additive);

            Destroy(gameObject);
        }
    }
}
