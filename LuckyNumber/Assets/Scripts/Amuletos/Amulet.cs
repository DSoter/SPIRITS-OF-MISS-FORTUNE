using UnityEngine;

public class Amulet : MonoBehaviour
{
    [SerializeField] bool isPasive; 
    [SerializeField] int frequencyOfActivation;
    [SerializeField] int turnOnActivate; // si es 0 no se activa en ningun turno en concreto
    [SerializeField] private int turnsWithoutActivation;
    
    public enum AmuletType
    {
        Clover, Neko, Ladybug, Horsehoe, NazarEye, Piano
    }
    [SerializeField] protected AmuletType tipo;
    public AmuletType Tipo => tipo;

    [SerializeField] private int numberOfStacks;
    public int NumberOfStacks {
        get { return numberOfStacks; } 
        set { numberOfStacks = value; } 
    }
    private Transform playerReference;
    public void ChangeTurn(int turn)
    {
        if (isPasive) { return; }
        if (turnOnActivate == turn)
        {
            ActivateXTimes();
        }
        Debug.Log($"Cambiamos el turno numero {turn}");
        if (frequencyOfActivation == 0) { return; }
        turnsWithoutActivation++;
        Debug.Log($"Actualizado numero sin actualizacion {turnsWithoutActivation}");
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
    public virtual void IsObtained()
    {

    }
    public virtual void IsLost(int numberOfStacks)
    {

    }
    public virtual void Activate()
    {
        if(playerReference == null)
        {
            playerReference = FindAnyObjectByType<MovingPlayer>().transform;
        }
        Debug.Log($"Se ha activado un amuleto");
    }
    public virtual int ActivatePasive(int coins)
    {
        return 0;
    }
}
