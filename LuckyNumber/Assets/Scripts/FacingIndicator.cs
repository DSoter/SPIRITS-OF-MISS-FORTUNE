using DG.Tweening;
using UnityEngine;

/// <summary>
/// Shows the direction the player is facing, on the outer side of their tile.
/// The object is centered on the player, and its sprite points down when it is not rotated.
/// </summary>
public class FacingIndicator : MonoBehaviour
{
    [SerializeField] private MovingPlayer player;
    [SerializeField] private Transform tip;

    [Header("Nudge")]
    [Tooltip("Distance the tip moves outwards when the player turns, in units.")]
    [SerializeField, Min(0f)] private float nudgeDistance = 0.11f;
    [SerializeField, Min(0f)] private float nudgeDuration = 0.15f;

    private Vector3 tipRestPosition;

    private void Awake()
    {
        tipRestPosition = tip.localPosition;
    }

    private void OnEnable()
    {
        player.AttackDirectionChanged += TurnTo;
        PointTo(player.AttackDirection);
    }

    private void OnDisable()
    {
        player.AttackDirectionChanged -= TurnTo;
        ResetTip();
    }

    private void TurnTo(Vector3 direction)
    {
        PointTo(direction);
        Nudge();
    }

    private void PointTo(Vector3 direction)
    {
        transform.localRotation = Quaternion.FromToRotation(Vector3.down, direction);
    }

    private void Nudge()
    {
        ResetTip();     // An interrupted nudge would leave the tip displaced
        tip.DOPunchPosition(Vector3.down * nudgeDistance, nudgeDuration, vibrato: 1, elasticity: 0f);
    }

    private void ResetTip()
    {
        tip.DOKill();
        tip.localPosition = tipRestPosition;
    }
}
