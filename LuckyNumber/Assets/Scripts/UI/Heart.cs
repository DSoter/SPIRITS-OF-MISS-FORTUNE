using UnityEngine;
using UnityEngine.UI;

public class Heart : MonoBehaviour
{
    private Color baseColor = new Color32(255, 55, 55, 255);
    private Color emptyColor = new Color32(132, 44, 44, 127);

    private Image _image;

    void Awake()
    {
        _image = GetComponent<Image>();
        _image.color = baseColor;
    }

    public void Regenerate() 
    {
        _image.color = baseColor;
    }

    public void Hurt()
    {
        _image.color = emptyColor;
    }
}
