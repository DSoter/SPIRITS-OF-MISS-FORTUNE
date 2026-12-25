using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Part of the attack bar with the damage map of one number
public class AttackBarSlot : MonoBehaviour
{
    public event Action<AttackBarSlot> HoverChanged;

    [SerializeField] private HoverTrigger hoverArea;
    [SerializeField] private RectTransform body;
    [SerializeField] private Image frame;
    [SerializeField] private DamageMap map;
    [SerializeField] private RectTransform numberLabel;
    [SerializeField] private TextMeshProUGUI number;

    [Header("Colors")]
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color currentColor = Color.yellow;
    [SerializeField] private Color emptyColor = Color.gray;
    [SerializeField] private Color previewColor = Color.yellow;

    [Header("Highlight")]
    [Tooltip("Scale while it is pointed at or shows a preview.")]
    [SerializeField, Min(1f)] private float highlightScale = 1.06f;

    private AttackBarMotion motion;
    private Sequence sequence;
    private BaseDamageAbility previewedAttack;
    private bool isCurrent;

    public int Face { get; private set; }
    public IReadOnlyList<DamageAbility> Attacks { get; private set; } = Array.Empty<DamageAbility>();
    public bool IsHovered => hoverArea.IsHovered;

    // Vertical limits, relative to the position of the slot
    public float Top => body.anchoredPosition.y + body.rect.height / 2f;
    public float Bottom => numberLabel.anchoredPosition.y - numberLabel.rect.height / 2f;

    private RectTransform Rect => (RectTransform)transform;
    private int Index => Face - 1;

    public void Initialize(int face, AttackBarMotion motion)
    {
        Face = face;
        this.motion = motion;
        number.text = $"{face}";

        PlaceFolded();
    }

    private void OnEnable()
    {
        hoverArea.HoverChanged += OnHoverChanged;
    }

    private void OnDisable()
    {
        hoverArea.HoverChanged -= OnHoverChanged;
    }

    public void ShowAttacks(IEnumerable<DamageAbility> attacks)
    {
        Attacks = attacks.ToList();
        previewedAttack = null;
        Refresh();
    }

    // Shows the result of adding the attack, highlighted over the rest
    public void ShowPreview(BaseDamageAbility attack)
    {
        previewedAttack = attack;
        Refresh();
    }

    public void ClearPreview()
    {
        if (previewedAttack == null) return;

        previewedAttack = null;
        Refresh();
    }

    public void SetCurrent(bool current)
    {
        isCurrent = current;
        Refresh();
    }

    public void Unfold()
    {
        gameObject.SetActive(true);
        RestartSequence();

        float startTime = Index * motion.Stagger;

        sequence.Insert(startTime, motion.Unfold(Rect, motion.GetUnfoldedPosition(Index)));
        sequence.Insert(startTime + motion.MoveDuration, numberLabel.DOScale(1f, motion.MoveDuration).SetEase(Ease.OutBack));
    }

    public void Fold()
    {
        RestartSequence();

        sequence.Join(motion.Fold(Rect));
        sequence.Join(numberLabel.DOScale(0f, motion.MoveDuration));
        sequence.OnComplete(PlaceFolded);
    }

    private void PlaceFolded()
    {
        motion.PlaceFolded(Rect);
        numberLabel.localScale = Vector3.zero;
        gameObject.SetActive(false);
    }

    private void RestartSequence()
    {
        sequence?.Kill();
        Rect.localRotation = Quaternion.identity;           // An interrupted twist would leave the slot tilted

        sequence = DOTween.Sequence()
            .SetUpdate(true)                // The altar and the shop stop the time scale
            .SetLink(gameObject);
    }

    private void OnHoverChanged()
    {
        Refresh();
        HoverChanged?.Invoke(this);
    }

    private void Refresh()
    {
        bool hasPreview = previewedAttack != null;
        Color idleColor = Attacks.Count > 0 ? normalColor : emptyColor;
        Color color = isCurrent ? currentColor : idleColor;

        map.Show(Attacks, previewedAttack);
        frame.color = hasPreview ? previewColor : color;
        number.color = frame.color;
        body.localScale = Vector3.one * (hasPreview || IsHovered ? highlightScale : 1f);
    }
}