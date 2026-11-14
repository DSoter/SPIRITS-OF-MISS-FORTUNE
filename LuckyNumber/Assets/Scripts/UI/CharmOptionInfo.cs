using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CharmOptionInfo : MonoBehaviour, IPointerMoveHandler, ISelectHandler
{
    private CharmInfo charmInfo;

    [SerializeField] private TextMeshProUGUI _optionName;
    [SerializeField] private TextMeshProUGUI _optionDescription;
    [SerializeField] private Image _icon;

    public void Initialize(CharmInfo charmInfo)
    {
        this.charmInfo = charmInfo;

        _optionName.text = charmInfo.Name;
        _optionDescription.text = charmInfo.Description;
        _icon.sprite = charmInfo.Icon;
    }

    public void Choose()
    {
        AudioManager.Instance.PlaySound("option_choose");
        GameManager.Instance.amuletManager.AddAmulet(charmInfo.Key);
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
