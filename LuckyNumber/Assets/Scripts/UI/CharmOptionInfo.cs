using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CharmOptionInfo : MonoBehaviour, IPointerMoveHandler, ISelectHandler
{

    private AmuletData amuletData;

    [SerializeField] private TextMeshProUGUI _optionName;
    [SerializeField] private TextMeshProUGUI _optionDescription;
    [SerializeField] private Image _icon;

    public void Initialize(AmuletData amuletData)
    {
        this.amuletData = amuletData;

        _optionName.text = amuletData.Name;
        _optionDescription.text = amuletData.Description;
        _icon.sprite = amuletData.Icon;
    }

    public void Choose()
    {
        AudioManager.Instance.PlaySound("option_choose");
        GameManager.Instance.amuletManager.AddAmulet(amuletData);
        SceneManager.UnloadSceneAsync("Charm_Selection");
        Time.timeScale = 1.0f;
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        EventSystem.current.SetSelectedGameObject(gameObject);
    }
    public void OnSelect(BaseEventData eventData)
    {
        AudioManager.Instance.PlaySound("option_select");
    }
}
