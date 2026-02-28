using UnityEngine;

[System.Serializable]
public class HelixLevelConfig
{
    [Header("Layout")]
    public int ringCount = 30;
    public float verticalSpacing = 1f;
    public int safeRingsAtStart = 5;

    [Header("Randomness")]
    [Range(0f, 1f)] public float bigSafeRingChance = 0.25f;
    [Range(0f, 1f)] public float mixedPatternChance = 0.4f;
    [Range(0f, 1f)] public float deadlyRingChance = 0.5f;

    [Header("Difficulty")]
    public bool scaleDifficulty = true;

    [Header("Pole")]
    public float extraPoleHeightTop = 3f;
}