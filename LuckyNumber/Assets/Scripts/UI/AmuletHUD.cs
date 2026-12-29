using UnityEngine;

public class AmuletHUD : MonoBehaviour
{
    [SerializeField] private MiniAmulet miniAmuletPrefab;

    private AmuletManager amuletManager;

    private void OnEnable()
    {
        amuletManager = GameManager.Instance.amuletManager;
        amuletManager.AmuletAdded += CreateIcon;
    }

    private void OnDisable()
    {
        amuletManager.AmuletAdded -= CreateIcon;    // The GameManager may be already destroyed when the game closes
    }

    private void Start()
    {
        // Iconos de los amuletos que ya existen al cargar la escena
        foreach (Amulet amulet in amuletManager.GetAmulets())
            CreateIcon(amulet);
    }

    private void CreateIcon(Amulet amulet)
    {
        MiniAmulet icon = Instantiate(miniAmuletPrefab, transform);
        icon.Initialize(amulet);
    }
}