using UnityEngine;

public class Piano : Amulet
{
    public new amuletType Tipo = amuletType.Piano;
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
