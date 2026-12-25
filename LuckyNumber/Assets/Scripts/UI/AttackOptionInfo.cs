using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AttackOptionInfo : MonoBehaviour, IPointerMoveHandler, ISelectHandler, IDeselectHandler
{
    public event Action<BaseDamageAbility, int> Selected;
    public event Action Deselected;

    private BaseDamageAbility ability;
    private int face;

    [SerializeField] private TextMeshProUGUI _optionName;
    [SerializeField] private TextMeshProUGUI _optionFace;
    [SerializeField] private TextMeshProUGUI _optionBaseDamage;
    [SerializeField] private Image _icon;

    public void Initialize(BaseDamageAbility ability, int face)
    {
        this.ability = ability;
        this.face = face;

        _optionName.text = ability.abilityName;
        _optionBaseDamage.text = $"{ability.baseDamage}";
        _icon.sprite = ability.Icon;

        _optionFace.text = $"{face}";
    }

    public void Choose()
    {
        AudioManager.Instance.PlaySound("option_choose");
        GameManager.Instance.characterAbilityManager.AddAttack(ability, face);
        SceneManager.UnloadSceneAsync("Attack_Selection");
        Time.timeScale = 1.0f;
    }



    public void OnPointerMove(PointerEventData eventData)
    {
        EventSystem.current.SetSelectedGameObject(gameObject);
    }

    public void OnSelect(BaseEventData eventData)
    {
        AudioManager.Instance.PlaySound("option_select");
        Selected?.Invoke(ability, face);
    }

    public void OnDeselect(BaseEventData eventData)
    {
        Deselected?.Invoke();
    }
}
