using TMPro;
using UnityEngine;
using UnityEngine.UI;

// One attack inside a slot of the attack bar
public class AttackBarCell : MonoBehaviour
{
    [SerializeField] private Image frame;
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI damage;
    [SerializeField] private TextMeshProUGUI count;

    public void Initialize(DamageAbility ability, int copies)
    {
        icon.sprite = ability.Icon;
        icon.enabled = ability.Icon != null;
        damage.text = $"{ability.damage}";

        count.text = $"x{copies}";
        count.gameObject.SetActive(copies > 1);
    }

    public void SetFrameColor(Color color)
    {
        frame.color = color;
    }
}
