using DG.Tweening;
using UnityEngine;

/// <summary>
/// Lesson 07：結果頁進場。
/// 縮放與淡入以 Sequence 同時進行（Append + Join），
/// 並以 SetUpdate(true) 讓動畫在 Time.timeScale = 0 的結算狀態仍能播放。
/// </summary>
[DisallowMultipleComponent]
public sealed class ResultPanelTween : MonoBehaviour
{
    [Header("動畫目標（可留空）")]
    [SerializeField, Tooltip("要縮放的結果面板；留空時使用自己的 RectTransform。")]
    private RectTransform scaleTarget;

    [SerializeField, Tooltip("要淡入的 CanvasGroup；留空時使用自己身上的 CanvasGroup。")]
    private CanvasGroup fadeTarget;

    [Header("動畫參數")]
    [SerializeField, Min(0.01f)]
    private float duration = 0.35f;

    [SerializeField, Min(0f), Tooltip("進場起始縮放倍率（相對於原本大小）。")]
    private float startScale = 0.8f;

    [SerializeField]
    private Ease scaleEase = Ease.OutBack;

    [SerializeField]
    private Ease fadeEase = Ease.OutQuad;

    private Vector3 originalScale = Vector3.one;
    private Sequence sequence;

    private void Awake()
    {
        if (scaleTarget == null)
        {
            scaleTarget = transform as RectTransform;
        }

        if (fadeTarget == null)
        {
            fadeTarget = GetComponent<CanvasGroup>();
        }

        if (scaleTarget != null)
        {
            originalScale = scaleTarget.localScale;
        }
    }

    private void OnEnable()
    {
        Play();
    }

    private void OnDisable()
    {
        sequence?.Kill();
        sequence = null;

        if (scaleTarget != null)
        {
            scaleTarget.localScale = originalScale;
        }

        if (fadeTarget != null)
        {
            fadeTarget.alpha = 1f;
        }
    }

    public void Play()
    {
        sequence?.Kill();
        sequence = DOTween.Sequence();

        if (scaleTarget != null)
        {
            scaleTarget.localScale = originalScale * startScale;
            sequence.Append(
                scaleTarget
                    .DOScale(originalScale, duration)
                    .SetEase(scaleEase));
        }

        if (fadeTarget != null)
        {
            fadeTarget.alpha = 0f;
            Tween fadeTween = DOTween
                .To(
                    () => fadeTarget.alpha,
                    value => fadeTarget.alpha = value,
                    1f,
                    duration)
                .SetEase(fadeEase);

            if (sequence.Duration() > 0f)
            {
                sequence.Join(fadeTween);
            }
            else
            {
                sequence.Append(fadeTween);
            }
        }

        // Sequence 的 SetUpdate 必須設在 Sequence 本身，
        // 結算時 Time.timeScale = 0，動畫仍要照常播放。
        sequence.SetUpdate(true);
    }
}
