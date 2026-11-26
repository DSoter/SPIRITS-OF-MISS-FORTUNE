using TMPro;
using UnityEngine;

public class KarmaCounter : MonoBehaviour
{
    private int currentKarma;

    [SerializeField] private TextMeshProUGUI karmaTMP;
    
    private void Start()
    {
        currentKarma = GameManager.Instance.characterAbilityManager.Karma;
        karmaTMP.text = currentKarma.ToString();
    }

    private void ManageModifiedKarma(int karma)
    {
        currentKarma = karma;
        karmaTMP.text = currentKarma.ToString();

    }

    private void OnEnable()
    {
        CharacterAbilityManager.onKarmaModified += ManageModifiedKarma;
    }

    private void OnDisable()
    {
        CharacterAbilityManager.onKarmaModified -= ManageModifiedKarma;
    }
}
