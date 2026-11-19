using UnityEngine;

public class Horsehoe : Amulet
{
    [SerializeField] GameObject TimeAttack;
    private MovingPlayer movingPlayer;
    private void Awake()
    {
        tipo = AmuletType.Horsehoe;
    }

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
