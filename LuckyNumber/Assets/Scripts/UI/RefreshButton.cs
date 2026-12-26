using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Button paid with karma. Its price rises with each use and starts over when the scene is loaded again
public class RefreshButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private TextMeshProUGUI priceText;
    [Tooltip("Graphics inside the button, darkened with it while it can't be paid.")]
    [SerializeField] private Graphic[] contents;

    [Header("Price")]
    [SerializeField, Min(0)] private int initialPrice = 15;
    [Tooltip("Karma added to the price after each use.")]
    [SerializeField, Min(0)] private int priceIncrease = 15;

    public event Action Refreshed;

    private int price;

    private void Awake()
    {
        price = initialPrice;
    }

    private void OnEnable()
    {
        button.onClick.AddListener(Use);
        CharacterAbilityManager.onKarmaModified += UpdateView;
    }

    private void OnDisable()
    {
        button.onClick.RemoveListener(Use);
        CharacterAbilityManager.onKarmaModified -= UpdateView;
    }

    private void Start()
    {
        UpdateView(GameManager.Instance.characterAbilityManager.Karma);
    }

    private void Use()
    {
        CharacterAbilityManager character = GameManager.Instance.characterAbilityManager;
        if (character.Karma < price) return;

        int paidPrice = price;
        price += priceIncrease;                 // Before paying, because the payment updates the view
        character.RemoveKarma(paidPrice);

        AudioManager.Instance.PlaySound("option_choose");
        Refreshed?.Invoke();
    }

    private void UpdateView(int karma)
    {
        bool isAffordable = karma >= price;

        priceText.text = price.ToString();
        button.interactable = isAffordable;

        Color tint = isAffordable ? button.colors.normalColor : button.colors.disabledColor;
        foreach (Graphic graphic in contents)
        {
            graphic.CrossFadeColor(tint, 0f, true, true);
        }
    }
}
