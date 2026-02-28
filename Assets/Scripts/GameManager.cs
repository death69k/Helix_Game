using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Ball")]
    public HelixBall ball;

    // Cached rings (top to bottom)
    List<HelixRingBreak> rings = new List<HelixRingBreak>();

    [Header("Level Progression")]
    public int currentLevel = 0;
    public HelixGenerator generator;


    [Header("Mode")]
    public bool endlessMode = false;

    [Header("Skyboxes")]
    public Material[] levelSkyboxes;

    [Header("Scoring")]
    public int CurrentScore { get; private set; }
    public int BestScore { get; private set; }

    [Header("Combo")]
    public int comboCount = 0;
    public int maxComboBonus = 3;

    [Header("Audio")]
    public AudioSource scoreAudioSource;
    public AudioClip scoreClip;

    public Transform ballSpawnPos;
    
    void Awake()
    {
        Instance = this;
        Camera.main.clearFlags = CameraClearFlags.Skybox;
    }

    public void RegisterRing(HelixRingBreak ring)
    {
        rings.Add(ring);

       
        rings.Sort((a, b) =>
            b.transform.position.y.CompareTo(a.transform.position.y));
    }

    public void RestartEndless()
    {
        ResetScore();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }


    public HelixRingBreak GetPassedRing(float previousY, float currentY)
    {
        for (int i = 0; i < rings.Count; i++)
        {
            float ringY = rings[i].transform.position.y;

            if (previousY > ringY && currentY < ringY)
            {
                return rings[i];
            }
        }
        return null;
    }


    public void RelocateBallToTop()
    {
        Rigidbody rb = ball.GetComponent<Rigidbody>();

   
        rb.isKinematic = true;

     

        ball.transform.position = ballSpawnPos.position;
        ball.ResetPreviousY();

        StartCoroutine(ReenablePhysics(rb));
    }

    IEnumerator ReenablePhysics(Rigidbody rb)
    {
        yield return new WaitForFixedUpdate(); 
        rb.isKinematic = false;
    }
    
    public void UnregisterRing(HelixRingBreak ring)
    {
        rings.Remove(ring);
    }

    public void LoadLevel(int levelIndex)
    {
        Time.timeScale = 1f;
        ResetScore();
        rings.Clear();
        currentLevel = levelIndex;

        generator.currentLevelIndex = currentLevel;

        generator.GenerateAll();


        UIManager.Instance.UpdateLevelCount(
            currentLevel,
            generator.levels.Length,
            endlessMode
        );
    }

    int lastSkyboxIndex = -1;

    void ApplySkybox()
    {
        if (levelSkyboxes == null || levelSkyboxes.Length == 0)
            return;

        int index;
        do
        {
            index = Random.Range(0, levelSkyboxes.Length);
        }
        while (index == lastSkyboxIndex && levelSkyboxes.Length > 1);

        lastSkyboxIndex = index;

        RenderSettings.skybox = levelSkyboxes[index];
        DynamicGI.UpdateEnvironment();
    }

    public void GameOver()
    {
        
        if (endlessMode)
        {
            HelixGenerator.Instance?.StopEndless();
        }

        UIManager.Instance.ShowGameOver();
        Time.timeScale = 0f;
    }

    public void NextLevel()
    {
        Time.timeScale = 1f;
        ResetScore();
        currentLevel++;
        HelixGenerator.Instance.currentLevelIndex++;

        HelixGenerator.Instance.GenerateAll();

        UIManager.Instance.UpdateLevelCount(
            HelixGenerator.Instance.currentLevelIndex,
            HelixGenerator.Instance.levels.Length,
            false
        );

        RelocateBallToTop();
        ApplySkybox() ;
    }

    public void RestartCurrentLevel()
    {
        ResetScore();

        LoadLevel(currentLevel);
        RelocateBallToTop();
        ApplySkybox();
    }

    public void LevelComplete()
    {
        Time.timeScale = 0f;
        UIManager.Instance.ShowWin(HasNextLevel());
    }
    bool HasNextLevel()
    {
        if (endlessMode) return true;
        return currentLevel + 1 < generator.levels.Length;
    }
    public void ResetScore()
    {
        CurrentScore = 0;
        comboCount = 0;
        
        UIManager.Instance.UpdateScore(CurrentScore, BestScore);
    }



    public void AddGapScore()
    {
        comboCount++;

        int bonus = Mathf.Clamp(comboCount, 1, maxComboBonus);
        CurrentScore += bonus;

        if (CurrentScore > BestScore)
            BestScore = CurrentScore;

        PlayScoreSound(bonus);
        UIManager.Instance.UpdateScore(CurrentScore, BestScore);
    }
    public void ResetCombo()
    {
        comboCount = 0;
    }
    void PlayScoreSound(int combo)
    {
        if (!scoreAudioSource || !scoreClip) return;

        scoreAudioSource.pitch = 1f + (combo - 1) * 0.1f;
        scoreAudioSource.PlayOneShot(scoreClip);
    }
}