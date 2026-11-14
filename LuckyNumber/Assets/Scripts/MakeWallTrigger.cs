using UnityEngine;

public class MakeWallTrigger : MonoBehaviour
{
    [SerializeField] private GameObject wall;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        wall.SetActive(true);
        Destroy(gameObject);
    }
}
