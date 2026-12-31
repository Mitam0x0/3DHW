using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Lesson 07：擊殺圖示雙曲線演出。
/// 第一條曲線（Spawn Curve）控制圖示「何時出現」的節奏，
/// 第二條曲線（Icon Ease）控制每張圖示「由大縮小」的動態。
/// 一隻敵人對應一張 Image，逐張出現。
/// </summary>
[DisallowMultipleComponent]
public sealed class ResultKillCountTween : MonoBehaviour
{
    [Header("擊殺圖示演出")]
    [SerializeField, Tooltip("Img_KillCountArea 上的 GridLayoutGroup。")]
    private GridLayoutGroup grid;

    [SerializeField, Tooltip("Grid 底下的範本 Image，執行時會被隱藏並複製。")]
    private Image imageTemplate;

    [Header("生成節奏")]
    [SerializeField, Min(0f)]
    private float startDelay = 0.35f;

    [SerializeField, Min(0.01f), Tooltip("全部擊殺圖示出現所需的總時間。")]
    private float revealDuration = 2.4f;

    [SerializeField, Tooltip("控制出現節奏的曲線（橫軸時間、縱軸完成比例）。")]
    private AnimationCurve spawnCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [Header("圖示動態")]
    [SerializeField, Min(0f), Tooltip("圖示出現時的起始縮放倍率。")]
    private float startScale = 1.7f;

    [SerializeField, Min(0.01f)]
    private float iconDuration = 0.25f;

    [SerializeField]
    private Ease iconEase = Ease.OutQuad;

    private readonly List<GameObject> spawnedIcons = new();
    private readonly List<Tween> iconTweens = new();

    private Tween revealTween;
    private Vector2 originalCellSize;
    private Vector2 originalSpacing;
    private GridLayoutGroup.Constraint originalConstraint;
    private int originalConstraintCount;
    private bool layoutCaptured;
    private int totalKills;
    private int spawnedCount;
    private float progress;

    private void OnEnable()
    {
        ClearSpawnedIcons();

        if (grid == null || imageTemplate == null ||
            imageTemplate.gameObject == grid.gameObject ||
            imageTemplate.transform.parent != grid.transform)
        {
            return;
        }

        CaptureLayout();
        imageTemplate.gameObject.SetActive(false);

        GameManager manager = GameManager.Instance;
        if (manager == null || !manager.IsGameOver)
        {
            return;
        }

        totalKills = Mathf.Max(0, manager.KillCount);
        if (totalKills == 0 || !ConfigureGrid(totalKills))
        {
            return;
        }

        spawnedCount = 0;
        progress = 0f;
        revealTween = DOTween
            .To(
                () => progress,
                value =>
                {
                    progress = value;
                    float eased = spawnCurve != null
                        ? spawnCurve.Evaluate(Mathf.Clamp01(value))
                        : Mathf.Clamp01(value);
                    SpawnUntil(Mathf.CeilToInt(eased * totalKills));
                },
                1f,
                Mathf.Max(0.01f, revealDuration))
            .SetDelay(Mathf.Max(0f, startDelay))
            .SetEase(Ease.Linear)
            .SetUpdate(true)
            .SetAutoKill(true);
    }

    private void OnDisable()
    {
        revealTween?.Kill();
        revealTween = null;

        foreach (Tween tween in iconTweens)
        {
            tween?.Kill();
        }

        iconTweens.Clear();
        RestoreLayout();
    }

    private void CaptureLayout()
    {
        if (layoutCaptured)
        {
            return;
        }

        originalCellSize = grid.cellSize;
        originalSpacing = grid.spacing;
        originalConstraint = grid.constraint;
        originalConstraintCount = grid.constraintCount;
        layoutCaptured = true;
    }

    private void RestoreLayout()
    {
        if (!layoutCaptured || grid == null)
        {
            return;
        }

        grid.cellSize = originalCellSize;
        grid.spacing = originalSpacing;
        grid.constraint = originalConstraint;
        grid.constraintCount = originalConstraintCount;
    }

    private bool ConfigureGrid(int count)
    {
        RectTransform gridRect = grid.transform as RectTransform;
        if (gridRect == null)
        {
            return false;
        }

        Vector2 area = gridRect.rect.size;
        if (area.x <= 0f || area.y <= 0f)
        {
            area = gridRect.sizeDelta;
        }

        if (area.x <= 0f || area.y <= 0f)
        {
            return false;
        }

        float aspect = area.x / area.y;
        int columns = Mathf.Clamp(
            Mathf.CeilToInt(Mathf.Sqrt(count * aspect)),
            1,
            count);
        int rows = Mathf.CeilToInt((float)count / columns);

        Vector2 spacing = originalSpacing;
        float cellWidth = (area.x - spacing.x * (columns - 1)) / columns;
        float cellHeight = (area.y - spacing.y * (rows - 1)) / rows;
        float cell = Mathf.Max(1f, Mathf.Min(cellWidth, cellHeight));

        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = columns;
        grid.cellSize = new Vector2(cell, cell);
        return true;
    }

    private void SpawnUntil(int targetCount)
    {
        int clampedTarget = Mathf.Clamp(targetCount, 0, totalKills);
        while (spawnedCount < clampedTarget)
        {
            SpawnIcon();
            spawnedCount++;
        }
    }

    private void SpawnIcon()
    {
        Image icon = Instantiate(imageTemplate, grid.transform);
        icon.name = $"KillIcon_{spawnedCount + 1:00}";
        icon.gameObject.SetActive(true);
        icon.raycastTarget = false;
        spawnedIcons.Add(icon.gameObject);

        Transform iconTransform = icon.transform;
        Vector3 targetScale = imageTemplate.transform.localScale;
        iconTransform.localScale = targetScale * startScale;

        Tween tween = iconTransform
            .DOScale(targetScale, iconDuration)
            .SetEase(iconEase)
            .SetUpdate(true)
            .SetAutoKill(true);
        iconTweens.Add(tween);
    }

    private void ClearSpawnedIcons()
    {
        foreach (GameObject icon in spawnedIcons)
        {
            if (icon != null)
            {
                Destroy(icon);
            }
        }

        spawnedIcons.Clear();
    }
}
