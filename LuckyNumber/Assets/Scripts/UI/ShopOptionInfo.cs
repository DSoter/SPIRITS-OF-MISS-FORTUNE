using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ShopOptionInfo : MonoBehaviour, IPointerMoveHandler, ISelectHandler
{

    private AmuletData amuletData;

    [SerializeField] private TextMeshProUGUI _optionName;
    [SerializeField] private TextMeshProUGUI _optionDescription;
    [SerializeField] private Image _icon;
    [SerializeField] private TextMeshProUGUI _priceText;
    private int _price;

    public void Initialize(AmuletData amuletData, int price)
    {
        this.amuletData = amuletData;

        _optionName.text = amuletData.Name;
        _optionDescription.text = amuletData.Description;
        _icon.sprite = amuletData.Icon;

        _price = price;
        _priceText.text = $"{price}";
    }

    public void Choose()
    {
        if(GameManager.Instance.characterAbilityManager.Karma >= _price)            // If player has enough money
        {
            GameManager.Instance.characterAbilityManager.RemoveKarma(_price);       // Remove the price from the total karma

            AudioManager.Instance.PlaySound("option_choose");
            GameManager.Instance.amuletManager.AddAmulet(amuletData);               // Add the new amulet to the manager
            Destroy(gameObject);
        }
        else
        {
            // COMPLETE: Play Error Sound
        }
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        EventSystem.current.SetSelectedGameObject(gameObject);
    }
    public void OnSelect(BaseEventData eventData)
    {
        AudioManager.Instance.PlaySound("option_select");
    }
}
