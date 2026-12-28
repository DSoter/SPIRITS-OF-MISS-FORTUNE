using UnityEngine;

public class CharmSelectionController : AmuletSelectionController
{
    protected override void InitializeCard(GameObject card, AmuletData charm)
    {
        card.GetComponent<CharmOptionInfo>().Initialize(charm);
    }
}
