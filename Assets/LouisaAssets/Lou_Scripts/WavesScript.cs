using UnityEngine;

public class WaveHandlerScript : MonoBehaviour
{
    [Header("Enemy Prefab Lists")]
    public GameObject[] commonEnemies;
    public GameObject[] uncommonEnemies;
    public GameObject[] rareEnemies;
    public GameObject[] legendaryEnemies;

    [Header("Music")]
    public AudioClip backgroundMusic;
    public float musicVolume = 0.5f;

    private AudioSource musicSource;

    [Header("Spawn Position")]
    public float spawnZ = -40f;
    public float minSpawnX = -7f;
    public float maxSpawnX = 7f;
    public float spawnY = 0f;

    [Header("Difficulty Progression (Minutes)")]
    public float uncommonStartsAfterMinutes = 2f;
    public float rareStartsAfterMinutes = 4f;
    public float legendaryStartsAfterMinutes = 6f;

    [Header("Spawn Delay Reduction Per Difficulty")]
    public float spawnDecrease = 0.5f;

    [Header("Common Spawn Time Range")]
    public Vector2 commonSpawnTime = new Vector2(3f, 6f);

    [Header("Uncommon Spawn Time Range")]
    public Vector2 uncommonSpawnTime = new Vector2(5f, 10f);

    [Header("Rare Spawn Time Range")]
    public Vector2 rareSpawnTime = new Vector2(5f, 10f);

    [Header("Legendary Spawn Time Range")]
    public Vector2 legendarySpawnTime = new Vector2(5f, 10f);

    public static float gameTimer = 0f;

    private float commonTimer = 0f;
    private float uncommonTimer = 0f;
    private float rareTimer = 0f;
    private float legendaryTimer = 0f;

    private float nextCommonSpawn;
    private float nextUncommonSpawn;
    private float nextRareSpawn;
    private float nextLegendarySpawn;

    [Header("WaveWatcher")]
    [SerializeField]
    private WaveWatcher waveWatcher;
    private bool hasCalledUncommon = false;
    private bool hasCalledRare = false;
    private bool hasCalledLegendary = false;

    void Start()
    {
        EnemyTarget.enemiesKilled = 0;
        

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.clip = backgroundMusic;
        musicSource.volume = musicVolume;
        musicSource.loop = true;
        musicSource.playOnAwake = false;

        if (backgroundMusic != null)
        {
            musicSource.Play();
        }

        gameTimer = 0f;
        nextCommonSpawn = GetSpawnTime(commonSpawnTime, 0);
        nextUncommonSpawn = GetSpawnTime(uncommonSpawnTime, 1);
        nextRareSpawn = GetSpawnTime(rareSpawnTime, 2);
        nextLegendarySpawn = GetSpawnTime(legendarySpawnTime, 3);

        //auto assign
        if (waveWatcher == null)
            waveWatcher = gameObject.GetComponent<WaveWatcher>();
    }

    void Update()
    {
        gameTimer += Time.deltaTime;

        HandleCommonSpawning();

        if (gameTimer >= uncommonStartsAfterMinutes * 60f)
        {
            // Save current wave level once
            if (!hasCalledUncommon)
            {
                if (waveWatcher != null)
                waveWatcher.GoToWaveLevel(WaveLevel.Uncommon);
                hasCalledUncommon = true;
            }   

            HandleUncommonSpawning();
        }

        if (gameTimer >= rareStartsAfterMinutes * 60f)
        {
            if (!hasCalledRare)
            {
                if (waveWatcher != null)
                waveWatcher.GoToWaveLevel(WaveLevel.Rare);
                hasCalledRare = true;
            }

            HandleRareSpawning();
        }

        if (gameTimer >= legendaryStartsAfterMinutes * 60f)
        {
            if (!hasCalledLegendary)
            {
                if (waveWatcher != null)
                waveWatcher.GoToWaveLevel(WaveLevel.Legendary);
                hasCalledLegendary = true;
            }

            HandleLegendarySpawning();
        }
    }

    void HandleCommonSpawning()
    {
        commonTimer += Time.deltaTime;

        if (commonTimer >= nextCommonSpawn)
        {
            SpawnEnemy(commonEnemies);

            commonTimer = 0f;
            nextCommonSpawn = GetSpawnTime(commonSpawnTime, GetDifficultyLevel());
        }
    }

    void HandleUncommonSpawning()
    {
        uncommonTimer += Time.deltaTime;

        if (uncommonTimer >= nextUncommonSpawn)
        {
            SpawnEnemy(uncommonEnemies);

            uncommonTimer = 0f;
            nextUncommonSpawn = GetSpawnTime(uncommonSpawnTime, GetDifficultyLevel());
        }
    }

    void HandleRareSpawning()
    {
        rareTimer += Time.deltaTime;

        if (rareTimer >= nextRareSpawn)
        {
            SpawnEnemy(rareEnemies);

            rareTimer = 0f;
            nextRareSpawn = GetSpawnTime(rareSpawnTime, GetDifficultyLevel());
        }
    }

    void HandleLegendarySpawning()
    {
        legendaryTimer += Time.deltaTime;

        if (legendaryTimer >= nextLegendarySpawn)
        {
            SpawnEnemy(legendaryEnemies);

            legendaryTimer = 0f;
            nextLegendarySpawn = GetSpawnTime(legendarySpawnTime, GetDifficultyLevel());
        }
    }

    float GetSpawnTime(Vector2 spawnRange, int difficultyLevel)
    {
        float min = spawnRange.x - (spawnDecrease * difficultyLevel);
        float max = spawnRange.y - (spawnDecrease * difficultyLevel);

        min = Mathf.Max(0.5f, min);
        max = Mathf.Max(min, max);

        return Random.Range(min, max);
    }

    int GetDifficultyLevel()
    {
        int level = 0;

        if (gameTimer >= uncommonStartsAfterMinutes * 60f)
            level++;

        if (gameTimer >= rareStartsAfterMinutes * 60f)
            level++;

        if (gameTimer >= legendaryStartsAfterMinutes * 60f)
            level++;

        return level;
    }

    void SpawnEnemy(GameObject[] enemyList)
    {
        if (enemyList == null || enemyList.Length == 0)
            return;

        int randomIndex = Random.Range(0, enemyList.Length);

        GameObject enemyToSpawn = enemyList[randomIndex];

        if (enemyToSpawn == null)
            return;

        float randomX = Random.Range(minSpawnX, maxSpawnX);

        Vector3 spawnPosition = new Vector3(randomX, spawnY, spawnZ);

        Instantiate(enemyToSpawn, spawnPosition, enemyToSpawn.transform.rotation);
    }
}
