using System;
using UnityEngine;
using UnityEngine.UI;

// Button paid with karma. Its price rises with each use and starts over when the scene is loaded again
public class RefreshButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private KarmaPrice karmaPrice;

    [Header("Price")]
    [SerializeField, Min(0)] private int initialPrice = 15;
    [Tooltip("Karma added to the price after each use.")]
    [SerializeField, Min(0)] private int priceIncrease = 15;

    public event Action Refreshed;

    private void OnEnable()
    {
        button.onClick.AddListener(Use);
    }

    private void OnDisable()
    {
        button.onClick.RemoveListener(Use);
    }

    private void Start()
    {
        karmaPrice.SetPrice(initialPrice);
    }

    private void Use()
    {
        if (!karmaPrice.TryPay()) return;

        karmaPrice.SetPrice(karmaPrice.Price + priceIncrease);

        AudioManager.Instance.PlaySound("option_choose");
        Refreshed?.Invoke();
    }
}
