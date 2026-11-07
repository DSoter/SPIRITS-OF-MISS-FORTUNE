using DG.Tweening;
using TMPro;
using UnityEngine;
using DG.Tweening;

public class StartText : MonoBehaviour
{
    [Header("Frecuency")]
    [SerializeField] private float _frecuency;

    [Space(5)]
    [Header("Color")]
    [SerializeField] private Color _targetColor;

    [Space(5)]
    [Header("Scale")]
    [SerializeField] private float _targetScale;

    private TextMeshProUGUI _tmp;

    void Start()
    {
        TryGetComponent<TextMeshProUGUI>(out _tmp);

        _tmp.DOColor(_targetColor, _frecuency)
            .SetEase(Ease.InQuad)
            .SetLoops(-1, LoopType.Yoyo);

        transform.DOScale(Vector3.one * _targetScale, _frecuency)
            .SetEase(Ease.InQuad)
            .SetLoops(-1, LoopType.Yoyo);
    }

}
