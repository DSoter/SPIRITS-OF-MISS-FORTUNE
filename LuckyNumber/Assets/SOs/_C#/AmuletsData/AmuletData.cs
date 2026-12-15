using UnityEngine;

public abstract class AmuletData : ScriptableObject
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
    [SerializeField] private Sprite miniIcon;
    public Sprite MiniIcon
    {
        get { return miniIcon; }
    }


    [SerializeField] [TextArea] private string description;
    public string Description
    {
        get { return description; }
    }

    public abstract Amulet CreateInstance();

}
