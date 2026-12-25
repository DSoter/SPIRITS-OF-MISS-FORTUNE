using TMPro;
using UnityEngine;
using UnityEngine.UI;

// One attack inside the details of a number
public class AttackBarCell : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI damage;
    [SerializeField] private TextMeshProUGUI count;

    public void Show(DamageAbility attack, int copies)
    {
        icon.sprite = attack.Icon;
        icon.enabled = attack.Icon != null;
        damage.text = $"{attack.damage}";
        count.text = $"x{copies}";
        count.gameObject.SetActive(copies > 1);
    }
}