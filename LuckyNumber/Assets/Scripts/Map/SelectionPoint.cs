using UnityEngine;
using UnityEngine.SceneManagement;

// Shared behaviour of the objects that open a selection scene when the player touches them
public abstract class SelectionPoint : MonoBehaviour
{
    protected abstract string SelectionScene { get; }
    protected abstract RandomStream Stream { get; }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) { return; }

        Time.timeScale = 0f;

        GameManager.Instance.runManager.BeginSelection(Stream, transform.position);
        SceneManager.LoadSceneAsync(SelectionScene, LoadSceneMode.Additive);

        Destroy(gameObject);
    }
}
