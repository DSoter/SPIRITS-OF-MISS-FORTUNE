using UnityEngine;

public class AmuletHUD : MonoBehaviour
{
    [SerializeField] private MiniAmulet miniAmuletPrefab;

    private void OnEnable()
    {
        GameManager.Instance.amuletManager.AmuletAdded += CreateIcon;
    }

    private void OnDisable()
    {
        GameManager.Instance.amuletManager.AmuletAdded -= CreateIcon;
    }

    private void Start()
    {
        // Iconos de los amuletos que ya existen al cargar la escena
        foreach (Amulet amulet in GameManager.Instance.amuletManager.GetAmulets())
            CreateIcon(amulet);
    }

    private void CreateIcon(Amulet amulet)
    {
        MiniAmulet icon = Instantiate(miniAmuletPrefab, transform);
        icon.Initialize(amulet);
    }
}