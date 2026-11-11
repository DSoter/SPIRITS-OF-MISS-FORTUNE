using UnityEngine;

public class Amulet : MonoBehaviour
{
    [SerializeField] int frequencyOfActivation;
    private int turnsWithoutActivation;
    [SerializeField] int turnOnActivate; // si es 0 no se activa en ningun turno en concreto
    [SerializeField] Sprite selectionImage;
    [SerializeField] Sprite iconImage;

    private int numberOfStacks;
    public void ChangeTurn(int turn)
    {
        if (turnOnActivate == turn)
        {
            Activate();
        }
        if (frequencyOfActivation == 0) { return; }
        turnsWithoutActivation++;
        if (turnsWithoutActivation  >= frequencyOfActivation)
        {
            Activate();
            turnsWithoutActivation = 0;
        }
    }
    public virtual void Activate()
    {
        Debug.Log($"Se ha activado un amuleto");
    }
}
