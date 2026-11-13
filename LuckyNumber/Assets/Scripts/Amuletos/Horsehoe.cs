using UnityEngine;

public class Horsehoe : Amulet
{
    public new amuletType Tipo = amuletType.Horsehoe;
    [SerializeField] GameObject TimeAttack;
    private MovingPlayer movingPlayer;
    public override void Activate()
    {
        if (movingPlayer == null)
        {
            movingPlayer = FindAnyObjectByType<MovingPlayer>();
        }
        Instantiate(TimeAttack, movingPlayer.transform);
        base.Activate();
    }
}
