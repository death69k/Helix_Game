using UnityEngine;

public class GameModeController : MonoBehaviour
{
    public static GameModeController Instance;

    public GameMode currentMode = GameMode.None;

    public HelixGenerator helixGenerator;

    void Awake()
    {
        Instance = this;
    }

    public void StartNormalMode()
    {
        currentMode = GameMode.Normal;

        helixGenerator.enabled = true;
        helixGenerator.GenerateAll();

        
        UIManager.Instance.UpdateLevelCount(
            helixGenerator.currentLevelIndex,
            helixGenerator.levels.Length,
            false
        );
    }

    public void StartEndlessMode()
    {
        currentMode = GameMode.Endless;


        helixGenerator.enabled = true;
        helixGenerator.enableEndless = true;
        helixGenerator.GenerateAll();

        
        
        UIManager.Instance.UpdateLevelCount(
            0,
            0,
            true
        );
    }
}