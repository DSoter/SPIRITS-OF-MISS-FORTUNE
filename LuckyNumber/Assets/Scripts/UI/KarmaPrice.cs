using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Price in karma of a button, which is disabled and darkened while the player can't pay it
public class KarmaPrice : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private TextMeshProUGUI priceText;
    [Tooltip("Graphics darkened while the price can't be paid.")]
    [SerializeField] private Graphic[] contents;

    public int Price { get; private set; }
    public bool IsAffordable => Character.Karma >= Price;

    private CharacterAbilityManager Character => GameManager.Instance.characterAbilityManager;

    private void OnEnable()
    {
        CharacterAbilityManager.onKarmaModified += OnKarmaModified;
    }

    private void OnDisable()
    {
        CharacterAbilityManager.onKarmaModified -= OnKarmaModified;
    }

    public void SetPrice(int price)
    {
        Price = price;
        priceText.text = price.ToString();
        UpdateView();
    }

    public bool TryPay()
    {
        if (!IsAffordable) return false;

        Character.RemoveKarma(Price);
        return true;
    }

    private void OnKarmaModified(int karma) => UpdateView();

    private void UpdateView()
    {
        button.interactable = IsAffordable;

        Color tint = IsAffordable ? button.colors.normalColor : button.colors.disabledColor;
        foreach (Graphic graphic in contents)
        {
            graphic.CrossFadeColor(tint, 0f, true, true);
        }
    }
}
