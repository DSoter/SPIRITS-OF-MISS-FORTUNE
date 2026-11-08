using DG.Tweening;
using UnityEngine;

public class Skeleton : Enemy
{
    private int oddWalk = 0;
    public override void TakeTurn()
    {
        Debug.Log("Camina");
        if (oddWalk == 0)
        {
            oddWalk = 1;
            Vector3 lookingDirection = new Vector3(0, -1, 0);
            if (base.isMovingTowardsPlayer(lookingDirection))
            {
                base.Attack(lookingDirection);
            }
            else if (base.isMovingTowardsAWall(lookingDirection))
            {
                Debug.Log("El enemigo es to tonto");
            }
            else
            {
                //MoveOneTile(lookingDirection);
                transform.DOMove(transform.position + lookingDirection, enemyActionDuration);
            }

        }
        else
        {
            oddWalk = 0;
            Vector3 lookingDirection = new Vector3(0, 1, 0);
            if (base.isMovingTowardsPlayer(lookingDirection))
            {
                base.Attack(lookingDirection);
            }
            else if (base.isMovingTowardsAWall(lookingDirection))
            {
                Debug.Log("El enemigo es to tonto");
            }
            else
            {
                //MoveOneTile(lookingDirection);
                transform.DOMove(transform.position + lookingDirection, enemyActionDuration);
            }
        }
        base.TakeTurn();
    }

}
