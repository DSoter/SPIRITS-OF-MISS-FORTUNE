using UnityEngine;

public class ActionItem
{
    //public enum InputAction { Punch, Kick, Jump, Block };
    public enum InputAction {Move};
    public InputAction Action;
    public float Timestamp;
    public Vector3 DirectionAction;

    public static float TimeBeforeActionsExpire = 0.2f;

    //Constructor
    public ActionItem(InputAction ia, float stamp, Vector3 direction)
    {
        Action = ia;
        Timestamp = stamp;
        DirectionAction = direction;
    }

    //returns true if this action hasn't expired due to the timestamp
    public bool CheckIfValid()
    {
        bool returnValue = false;
        if (Timestamp + TimeBeforeActionsExpire >= Time.time)
        {
            returnValue = true;
        }
        return returnValue;
    }
}
