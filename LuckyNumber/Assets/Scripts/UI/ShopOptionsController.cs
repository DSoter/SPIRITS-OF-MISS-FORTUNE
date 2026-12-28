using UnityEngine;

public class ShopOptionsController : AmuletSelectionController
{
    [SerializeField] private int itemsPrice = 30;

    protected override void InitializeCard(GameObject card, AmuletData charm)
    {
        card.GetComponent<ShopOptionInfo>().Initialize(charm, itemsPrice);
    }
}
