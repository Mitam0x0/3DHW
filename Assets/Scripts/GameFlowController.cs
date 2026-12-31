using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// 只負責暫停、繼續、重玩與返回標題。
/// 結果頁的顯示與資料填入由 GamePhaseController 唯一負責，
/// 避免兩個控制器互相覆蓋結果頁與時間狀態（Lesson 06）。
/// </summary>
[DisallowMultipleComponent]
public sealed class GameFlowController : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject levelUpPanel;
    [SerializeField] private string titleScene = "Title Scene";

    private bool manuallyPaused;

    private void Start()
    {
        if (gameManager == null)
        {
            gameManager = GameManager.Instance;
        }

        if (gameManager == null || pausePanel == null || levelUpPanel == null)
        {
            Debug.LogError("遊戲流程缺少必要的面板或 GameManager。", this);
            enabled = false;
            return;
        }

        pausePanel.SetActive(false);
        gameManager.GameOverStarted += HandleGameOver;
    }

    private void Update()
    {
        if (gameManager == null || gameManager.IsGameOver)
        {
            return;
        }

        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (manuallyPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    public void Pause()
    {
        if (gameManager.IsGameOver || manuallyPaused ||
            levelUpPanel.activeInHierarchy || Time.timeScale <= 0f)
        {
            return;
        }

        manuallyPaused = true;
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        if (!manuallyPaused || gameManager.IsGameOver ||
            levelUpPanel.activeInHierarchy)
        {
            return;
        }

        manuallyPaused = false;
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void Restart()
    {
        if (!gameManager.IsGameOver && !manuallyPaused)
        {
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToTitle()
    {
        if (!Application.CanStreamedLevelBeLoaded(titleScene))
        {
            Debug.LogError("請確認標題場景已納入 Build Profiles。", this);
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(titleScene);
    }

    private void HandleGameOver()
    {
        // 結果頁由 GamePhaseController 顯示；這裡只收起暫停面板，
        // 不再操作結果頁，也不覆寫 Time.timeScale。
        manuallyPaused = false;
        pausePanel.SetActive(false);
    }

    private void OnDestroy()
    {
        if (gameManager != null)
        {
            gameManager.GameOverStarted -= HandleGameOver;
        }
    }
}
