using Unity.VisualScripting;
using UnityEngine;

public class HelixGenerator : MonoBehaviour
{

    HelixLevelConfig CurrentLevel
    {
        get
        {
            if (levels == null || levels.Length == 0)
            {
                Debug.LogError("No levels configured!");
                return null;
            }

            int index = Mathf.Clamp(currentLevelIndex, 0, levels.Length - 1);
            return levels[index];
        }
    }
    CentralPoleMesh pole;
    [Header("Levels")]
    public HelixLevelConfig[] levels;

    [Header("Level Control")]
    public int currentLevelIndex = 0;

    [Header("Platforms")]
    public HelixPlatformMesh platformPrefab;
    public int ringCount = 30;
    public float verticalSpacing = 1.0f;

    [Header("Randomness Control")]
    [Range(0f, 1f)] public float bigSafeRingChance = 0.25f;
    [Range(0f, 1f)] public float mixedPatternChance = 0.4f;
    [Range(0f, 1f)] public float deadlyRingChance = 0.5f;

    [Header("Difficulty Scaling")]
    public bool scaleDifficulty = true;
    public int safeRingsAtStart = 5;

    [Header("Central Pole")]
    public CentralPoleMesh polePrefab;
    public float extraPoleHeightTop = 3f;

    [Header("Finish Platform")]
    public FinishPlatformMesh finishPrefab;

    [Header("Endless Mode (Additive)")]
    public bool enableEndless = false;   
    public int endlessChunkSize = 15;

    float endlessCurrentY;
    int endlessChunksGenerated;
    bool stopEndless;

    public static HelixGenerator Instance;
    float nextChunkTriggerY;
    public float chunkTriggerOffset = 5f;
    float endlessBottomY;
   

    void Awake()
    {
        Instance = this;
    }

  
    public void GenerateAll()
    {
        if (enableEndless == false && CurrentLevel == null) return;

        ClearAll();
        GeneratePole();

        if (enableEndless)
        {
            
            endlessBottomY = 0f;
            endlessChunksGenerated = 0;
            stopEndless = false;

            UIManager.Instance.UpdateLevelCount(0, 0, true);
            GenerateEndlessChunk();
        }
        else
        {
           
            GeneratePlatforms();
            GenerateFinishPlatform();
        }
    }

    
    void GeneratePlatforms()
    {
        HelixLevelConfig lvl = CurrentLevel;

        for (int i = 0; i < lvl.ringCount; i++)
        {
            HelixPlatformMesh platform = Instantiate(platformPrefab, transform);
            if (!platform.TryGetComponent(out HelixRingBreak ringBreak))
            {
                platform.AddComponent<HelixRingBreak>();
            }
            
            platform.transform.localPosition = Vector3.down * i * lvl.verticalSpacing;

            float randomAngle = Random.Range(0f, 360f);

            bool allowDeadly = i >= lvl.safeRingsAtStart;

            if (lvl.scaleDifficulty)
            {
                float progress = i / (float)(lvl.ringCount - 1);
                allowDeadly &= Random.value < Mathf.Lerp(0.2f, lvl.deadlyRingChance, progress);
            }
            else
            {
                allowDeadly &= Random.value < lvl.deadlyRingChance;
            }

            platform.spawnDeadlyArcs = allowDeadly;

            if (Random.value < lvl.bigSafeRingChance)
            {
                platform.useRandomPattern = false;
                platform.safeArcAngle = 300f;
            }
            else
            {
                platform.useRandomPattern = true;
            }

            platform.Generate(randomAngle);
        }
    }


    public void GenerateEndlessChunk()
    {
        if (!enableEndless || stopEndless) return;

        for (int i = 0; i < endlessChunkSize; i++)
        {
            HelixPlatformMesh platform = Instantiate(platformPrefab, transform);

            if (!platform.TryGetComponent(out HelixRingBreak ringBreak))
                platform.AddComponent<HelixRingBreak>();

          
            endlessBottomY -= verticalSpacing;
            platform.transform.localPosition = new Vector3(0f, endlessBottomY, 0f);

            float randomAngle = Random.Range(0f, 360f);

            platform.spawnDeadlyArcs = Random.value < deadlyRingChance;
            platform.useRandomPattern = Random.value >= bigSafeRingChance;

            platform.Generate(randomAngle);
        }

       
        if (pole != null)
        {
            pole.SetBottom(endlessBottomY);
        }

        endlessChunksGenerated++;

        UIManager.Instance.UpdateLevelCount(endlessChunksGenerated, 0, true);
        DifficultyManager.Instance?.IncreaseDifficulty(endlessChunksGenerated);
    }

    public void StopEndless()
    {
        stopEndless = true;
    }

   
    void GeneratePole()
    {
        HelixLevelConfig lvl = CurrentLevel;

        pole = Instantiate(polePrefab, transform);

        float baseHeight;
        float finalHeight;

     
        if (!enableEndless)
        {
            baseHeight = lvl.ringCount * lvl.verticalSpacing;
            finalHeight = baseHeight + extraPoleHeightTop;

            pole.Generate(finalHeight);

            float upwardOffset = extraPoleHeightTop / 2f;
            pole.transform.localPosition =
                Vector3.down * (baseHeight / 2f) + Vector3.up * upwardOffset;
        }
       
        else
        {
          
            baseHeight = endlessChunkSize * verticalSpacing;
            finalHeight = baseHeight + extraPoleHeightTop;

            pole.Generate(finalHeight);

            float upwardOffset = extraPoleHeightTop / 2f;
            pole.transform.localPosition =
                Vector3.down * (baseHeight / 2f) + Vector3.up * upwardOffset;
        }
    }

   
    void GenerateFinishPlatform()
    {
        HelixLevelConfig lvl = CurrentLevel;

        FinishPlatformMesh finish = Instantiate(finishPrefab, transform);

        float totalHeight = lvl.ringCount * lvl.verticalSpacing;
        finish.Generate();

        float overlapUp = 0.12f;
        finish.transform.localPosition =
            Vector3.down * (totalHeight + finish.height / 2f) + Vector3.up * overlapUp;
    }

    void ClearAll()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
            DestroyImmediate(transform.GetChild(i).gameObject);
    }
    public void TryGenerateNextEndlessChunk(float playerY)
    {
        if (!enableEndless) return;
        if (stopEndless) return;

     
        if (playerY < nextChunkTriggerY)
        {
            GenerateEndlessChunk();

          
            nextChunkTriggerY -= endlessChunkSize * verticalSpacing;
        }
    }
}