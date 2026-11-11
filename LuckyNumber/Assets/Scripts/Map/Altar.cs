using UnityEngine;
using UnityEngine.SceneManagement;

public class Altar : MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.CompareTag("Player"))
        {
            Time.timeScale = 0f;

            Debug.Log("LOADING ATTACK SELECTION");
            SceneManager.LoadSceneAsync("Attack_Selection", LoadSceneMode.Additive);

            Destroy(gameObject);
        }
    }
}
