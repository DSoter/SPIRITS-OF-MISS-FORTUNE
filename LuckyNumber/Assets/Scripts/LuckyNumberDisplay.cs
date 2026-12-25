using TMPro;
using UnityEngine;

public class LuckyNumberDisplay : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI numberDisplay;

    private void Start()
    {
        ChangeDisplayedNumber(GameManager.Instance.luckyNumberManager.ActualFace);
    }

    public void ChangeDisplayedNumber(int number)
    {
        //Que pocholo meta animaciones
        numberDisplay.text = number.ToString();
    }
}
