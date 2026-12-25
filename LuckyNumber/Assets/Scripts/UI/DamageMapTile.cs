using TMPro;
using UnityEngine;
using UnityEngine.UI;

// One tile of a damage map
public class DamageMapTile : MonoBehaviour
{
    [SerializeField] private Image background;
    [SerializeField] private TextMeshProUGUI damage;

    public void Show(Color color)
    {
        background.color = color;
        damage.text = string.Empty;
    }

    public void Show(Color color, int totalDamage, Color textColor)
    {
        background.color = color;
        damage.text = $"{totalDamage}";
        damage.color = textColor;
    }
}