using UnityEngine;

public class Horsehoe : Amulet
{
    public new amuletType Tipo = amuletType.Ladybug;
    private MovingPlayer movingPlayer;
    public override void Activate()
    {
        if (movingPlayer == null)
        {
            movingPlayer = FindAnyObjectByType<MovingPlayer>();
        }
        //crear un objeto horsehoe que en el turno siguiente pegue
        base.Activate();
    }
}
