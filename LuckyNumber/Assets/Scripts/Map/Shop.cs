using UnityEngine;
using UnityEngine.SceneManagement;

public class Shop : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.CompareTag("Player"))
        {
            Time.timeScale = 0f;

            Debug.Log("LOADING SHOP SCENE");
            SceneManager.LoadSceneAsync("Shop_Scene", LoadSceneMode.Additive);

            Destroy(gameObject);
        }
    }
}
