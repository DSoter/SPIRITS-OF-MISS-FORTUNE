using UnityEngine;

public class PickupCoin : MonoBehaviour
{
    [SerializeField] int numberOfCoins;
    public int NumberOfCoins {  get { return numberOfCoins; } set { numberOfCoins = value; } }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
    }
}
