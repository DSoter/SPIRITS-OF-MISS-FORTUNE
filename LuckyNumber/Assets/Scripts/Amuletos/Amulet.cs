using UnityEngine;

public class Amulet : MonoBehaviour
{
    [SerializeField] int frequencyOfActivation;
    private int turnsWithoutActivation;
    [SerializeField] int turnOnActivate; // si es 0 no se activa en ningun turno en concreto
    [SerializeField] Sprite selectionImage;
    [SerializeField] Sprite iconImage;
    public enum amuletType
    {
        Clover, Neko
    }
    [SerializeField] amuletType tipo;
    public amuletType Tipo { get; }

    private int numberOfStacks;
    public int NumberOfStacks;
    private Transform playerReference;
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
            ActivateXTimes();
            turnsWithoutActivation = 0;
        }
    }
    private void ActivateXTimes()
    {
        for (int i = 0; i < numberOfStacks; i++)
        {
            Activate();
        }
    }
    public virtual void Activate()
    {
        if(playerReference == null)
        {
            playerReference = FindAnyObjectByType<MovingPlayer>().transform;
        }
        Debug.Log($"Se ha activado un amuleto");
    }
}
