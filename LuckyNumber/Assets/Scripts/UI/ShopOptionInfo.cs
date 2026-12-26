using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ShopOptionInfo : MonoBehaviour, IPointerMoveHandler, ISelectHandler
{

    private AmuletData amuletData;

    [SerializeField] private TextMeshProUGUI _optionName;
    [SerializeField] private TextMeshProUGUI _optionDescription;
    [SerializeField] private Image _icon;
    [SerializeField] private KarmaPrice _karmaPrice;

    public void Initialize(AmuletData amuletData, int price)
    {
        this.amuletData = amuletData;

        _optionName.text = amuletData.Name;
        _optionDescription.text = amuletData.Description;
        _icon.sprite = amuletData.Icon;

        _karmaPrice.SetPrice(price);
    }

    public void Choose()
    {
        if (!_karmaPrice.TryPay()) return;

        AudioManager.Instance.PlaySound("option_choose");
        GameManager.Instance.amuletManager.AddAmulet(amuletData);               // Add the new amulet to the manager
        Destroy(gameObject);
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        if (!_karmaPrice.IsAffordable) return;                                  // A disabled card can't be selected

        EventSystem.current.SetSelectedGameObject(gameObject);
    }
    public void OnSelect(BaseEventData eventData)
    {
        AudioManager.Instance.PlaySound("option_select");
    }
}
