using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MiniAmulet : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI count;
    [SerializeField] private GameObject infoBox;
    [SerializeField] private TextMeshProUGUI infoName;
    [SerializeField] private TextMeshProUGUI infoDescription;

    private Amulet amulet;

    private void Awake()
    {
        var infoBoxCanvas = infoBox.GetComponent<Canvas>();

        infoBoxCanvas.overrideSorting = true;
        infoBoxCanvas.sortingLayerName = "UI";
        infoBoxCanvas.sortingOrder = 20;
    }

    public void Initialize(Amulet amulet)
    {
        this.amulet = amulet;

        iconImage.sprite = amulet.Data.MiniIcon;
        infoName.text = amulet.Data.Name;
        UpdateInfo();

        amulet.StacksChanged += UpdateInfo;
        amulet.Unequipped += OnUnequipped;
    }

    private void UpdateInfo()
    {
        count.text = $"{amulet.Counter}";
        infoDescription.text = amulet.Info;   // La descripción puede depender de los stacks
    }

    private void OnUnequipped()
    {
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (amulet == null) return;

        amulet.StacksChanged -= UpdateInfo;
        amulet.Unequipped -= OnUnequipped;
    }

    public void OnPointerEnter(PointerEventData eventData) => infoBox.SetActive(true);
    public void OnPointerExit(PointerEventData eventData) => infoBox.SetActive(false);
}