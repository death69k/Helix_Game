using UnityEngine;

public class DifficultyManager : MonoBehaviour
{
    public static DifficultyManager Instance;

    public HelixGenerator generator;

    [Header("Difficulty Speed")]
    public float increaseStep = 0.02f;
    public int chunksPerIncrease = 2;

    private void Awake()
    {
        Instance = this;
    }

    public void IncreaseDifficulty(int chunksGenerated)
    {
        if (chunksGenerated % chunksPerIncrease != 0)
            return;

        generator.bigSafeRingChance = Mathf.Clamp01(
            generator.bigSafeRingChance - increaseStep
        );

        generator.mixedPatternChance = Mathf.Clamp01(
            generator.mixedPatternChance - increaseStep * 0.5f
        );

        generator.deadlyRingChance = Mathf.Clamp01(
            generator.deadlyRingChance + increaseStep
        );
    }
}