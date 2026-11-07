using TMPro;
using UnityEngine;

public class LuckyNumberDisplay : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI numberDisplay;


    public void ChangeDisplayedNumber(int number)
    {
        //Que pocholo meta animaciones
        numberDisplay.text = number.ToString();
    }
}
