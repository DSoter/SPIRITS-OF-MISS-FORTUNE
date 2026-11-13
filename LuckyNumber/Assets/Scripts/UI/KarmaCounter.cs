using TMPro;
using UnityEngine;

public class KarmaCounter : MonoBehaviour
{
    private int currentCoins;
    [SerializeField] private TextMeshProUGUI KarmaText;
    
    private void Awake()
    {
        currentCoins = FindAnyObjectByType<CharacterAbilityManager>().NumberOfCoins;
        KarmaText.text = currentCoins.ToString();
    }
    public int CurrentCoins
    {
        get { return currentCoins; }
        set { currentCoins = value; }//poner aqui lo del maneki neko si eso
    }
    private void OnEnable()
    {
        CharacterAbilityManager.onMoneyModified -= ManageMoney;
    }

    private void OnDisable()
    {
        CharacterAbilityManager.onMoneyModified -= ManageMoney;
    }
    private void ManageMoney(int numberOfCoins)
    {
        currentCoins += numberOfCoins;
        KarmaText.text = currentCoins.ToString();

    }
}
