using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class ResultScreenPresenter : MonoBehaviour
{
    [Header("結果頁文字（可留空）")]
    [SerializeField, Tooltip("指定 ResultUIRoot 下的 TextTime_Value。")]
    private Text textTimeValue;

    [SerializeField, Tooltip("指定 ResultUIRoot 下的 TextScore_Value。")]
    private Text textScoreValue;

    [SerializeField, Tooltip("指定擊殺數文字；未建立時可留空。")]
    private Text textKillValue;

    [SerializeField, Tooltip("指定等級文字；未建立時可留空。")]
    private Text textLevelValue;

    [SerializeField, Tooltip("指定最大生命文字；未建立時可留空。")]
    private Text textMaxHealthValue;

    [Header("分數設定")]
    [SerializeField, Min(0), Tooltip("每擊殺一隻敵人獲得的分數。")]
    private int pointsPerKill = 1;

    public void ShowSurvivalTime(float elapsedSeconds)
    {
        SetText(textTimeValue, FormatTime(elapsedSeconds));
    }

    public void ShowResult(
        float elapsedSeconds,
        int killCount,
        int level,
        float maxHealth)
    {
        int safeKillCount = Mathf.Max(0, killCount);
        int score = safeKillCount * Mathf.Max(0, pointsPerKill);

        SetText(textTimeValue, FormatTime(elapsedSeconds));
        SetText(textScoreValue, score.ToString());
        SetText(textKillValue, safeKillCount.ToString());
        SetText(textLevelValue, Mathf.Max(1, level).ToString());
        SetText(
            textMaxHealthValue,
            Mathf.RoundToInt(Mathf.Max(0f, maxHealth)).ToString());
    }

    private static string FormatTime(float elapsedSeconds)
    {
        int totalSeconds = Mathf.Max(0, Mathf.FloorToInt(elapsedSeconds));
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;
        return $"{minutes:00}:{seconds:00}";
    }

    private static void SetText(Text target, string value)
    {
        if (target != null)
        {
            target.text = value;
        }
    }
}
