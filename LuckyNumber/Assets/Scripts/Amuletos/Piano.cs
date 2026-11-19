using UnityEngine;

public class Piano : Amulet
{
    [SerializeField] GameObject TimeAttack;
    private MovingPlayer movingPlayer;

    private void Awake()
    {
        tipo = AmuletType.Piano;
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
