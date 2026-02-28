using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Panels")]
    public GameObject startPanel;
    public GameObject gameOverPanel;
    public GameObject winPanel;
    public GameObject hudPanel;

    [Header("Win UI")]
    public TMP_Text winText;
    public Button nextLevelButton;
    public TMP_Text levelCount;

    [Header("Score UI")]
    public TMP_Text scoreText;
    public TMP_Text bestScoreText;

    private bool isEndlessMode;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        HideAll();
        startPanel.SetActive(true);
        Time.timeScale = 0f;
        SetCursor(true);
    }

    public void HideAll()
    {
        if (startPanel) startPanel.SetActive(false);
        if (hudPanel) hudPanel.SetActive(false);
        if(gameOverPanel)gameOverPanel.SetActive(false);
        if(winPanel)winPanel.SetActive(false);
    }

    public void StartNormalMode()
    {
        isEndlessMode = false;
        StartGame();
        GameModeController.Instance.StartNormalMode();
    }

    public void StartEndlessMode()
    {
        isEndlessMode = true;
        StartGame();
        GameModeController.Instance.StartEndlessMode();
    }

    void StartGame()
    {
        HideAll();
        GameManager.Instance.ResetScore();

        hudPanel.SetActive(true);
        Time.timeScale = 1f;

        SetCursor(false);
    }

    
    public void ShowWin(bool hasNextLevel)
    {
        if (isEndlessMode) return;

        HideAll();
        winPanel.SetActive(true);

        SetCursor(true);

        if (hasNextLevel)
        {
            winText.text =
                    $"Score: {GameManager.Instance.CurrentScore}\nBest: {GameManager.Instance.BestScore}";
            nextLevelButton.gameObject.SetActive(true);
            nextLevelButton.interactable = true;
        }
        else
        {
            winText.text =
                $"Score: {GameManager.Instance.CurrentScore}\nBest: {GameManager.Instance.BestScore}";
            nextLevelButton.gameObject.SetActive(false);
        }
    }

  
    public void ShowGameOver()
    {
        Time.timeScale = 0f;
        HideAll();
        gameOverPanel.SetActive(true);

        SetCursor(true);

        nextLevelButton.gameObject.SetActive(false);
    }

   
    public void RestartLevel()
    {
        Time.timeScale = 2f;
        HideAll();

        SetCursor(false);

        if (isEndlessMode)
        {
            GameManager.Instance.RestartEndless();
        }
        else
        {
            GameManager.Instance.RestartCurrentLevel();
        }
        
        hudPanel.SetActive(true);
    }

    public void NextLevel()
    {
        Time.timeScale = 1f;
        HideAll();

        SetCursor(false);

        GameManager.Instance.NextLevel();

        hudPanel.SetActive(true);
    }

 
    public void UpdateLevelCount(int currentLevel, int totalLevels, bool endlessMode)
    {
        if (endlessMode)
        {
            levelCount.text = "Endless";
        }
        else
        {
            levelCount.text = $"LEVEL {currentLevel + 1} / {totalLevels}";
        }
    }
    public void QuitBtn()
    {
        Application.Quit();
    }

    public void UpdateScore(int score, int best)
    {
        if (scoreText)
            scoreText.text = "Score: " + score;

        if (bestScoreText)
            bestScoreText.text = "Best: " + best;
    }
    void SetCursor(bool visible)
    {
        Cursor.visible = visible;
        Cursor.lockState = visible ? CursorLockMode.None : CursorLockMode.Locked;
    }
    public void MainMenubtn()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}