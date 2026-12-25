using System;
using DG.Tweening;
using UnityEngine;

// Settings and tweens shared by every piece of the attack bar
[Serializable]
public class AttackBarMotion
{
    [Tooltip("Distance from the turn counter to the center of the first piece.")]
    [SerializeField, Min(0f)] private float firstDistance = 179f;
    [Tooltip("Distance between the centers of two neighbouring pieces.")]
    [SerializeField, Min(0f)] private float spacing = 242f;
    [Tooltip("Seconds a piece takes to unfold, and also to fold.")]
    [SerializeField, Min(0f)] private float moveDuration = 0.15f;
    [SerializeField] private Ease moveEase = Ease.OutCubic;
    [Tooltip("Seconds between the start of one piece and the next.")]
    [SerializeField, Min(0f)] private float stagger = 0.02f;
    [Tooltip("Maximum rotation, in degrees, while a piece moves.")]
    [SerializeField] private float twistAngle = 12f;
    [SerializeField, Min(1)] private int twistVibrato = 5;
    [Tooltip("Scale of a folded piece, so that it stays hidden behind the turn counter.")]
    [SerializeField, Range(0f, 1f)] private float foldedScale = 0.3f;

    public float Spacing => spacing;
    public float Start => firstDistance - spacing / 2f;
    public float MoveDuration => moveDuration;
    public float Stagger => stagger;

    public Vector2 GetUnfoldedPosition(int index) => Vector2.right * (firstDistance + index * spacing);

    // Slides the piece into place with a slight twist on the way
    public Tween Unfold(RectTransform piece, Vector2 position)
    {
        return DOTween.Sequence()
            .Join(piece.DOAnchorPos(position, moveDuration).SetEase(moveEase))
            .Join(piece.DOScale(1f, moveDuration).SetEase(moveEase))
            .Join(piece.DOPunchRotation(Vector3.forward * twistAngle, moveDuration, twistVibrato));
    }

    // Takes the piece back to where it came from
    public Tween Fold(RectTransform piece)
    {
        return DOTween.Sequence()
            .Join(piece.DOAnchorPos(Vector2.zero, moveDuration).SetEase(Ease.InQuad))
            .Join(piece.DOScale(foldedScale, moveDuration).SetEase(Ease.InQuad));
    }

    public void PlaceFolded(RectTransform piece)
    {
        piece.anchoredPosition = Vector2.zero;
        piece.localScale = Vector3.one * foldedScale;
    }
}
