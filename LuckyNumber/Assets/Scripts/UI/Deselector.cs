using UnityEngine;
using UnityEngine.EventSystems;

public class Deselector : MonoBehaviour
{
    public void Deselect()
    {
        // Clears the current selection from the EventSystem
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }

}
