using UnityEngine;

[CreateAssetMenu(fileName = "AmuletInfo", menuName = "Scriptable Objects/AmuletInfo")]
public class CharmInfo : ScriptableObject
{
    [SerializeField] private string amuletName;
    public string Name
    {
        get { return amuletName; }
    }


    [SerializeField] private Sprite icon;
    public Sprite Icon
    {
        get { return icon; }
    }


    [SerializeField] [TextArea] private string description;
    public string Description
    {
        get { return description; }
    }


    [SerializeField] private string key;
    public string Key
    {
        get { return key; }
    }
}
