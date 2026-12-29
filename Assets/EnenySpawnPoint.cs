using TMPro;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    [Header("Game Starts")]
    [SerializeField] private TextMeshProUGUI waveText;
    [SerializeField] private TextMeshProUGUI waveText2;
    [SerializeField] private float waveTextFadeTime = 2f;
    [SerializeField] private float waveSpawnDelay = 3f;

    [Header("Objects to Spawn")]
    [SerializeField] private GameObject bossPrefab;
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private Transform[] targets;

    [Header("Spawn Settings")]
    [SerializeField] private float difficultyMultiplier = 1f;
    [SerializeField] private int maxWaves = 5;
    [SerializeField] private int maxEnemiesPerWave = 12;
    [SerializeField] private float spawnDistance = 30f;

    private int currentWave = 0;
    private float waveSpawnInterval = 10f;
    private WaitForSeconds spawnDelay;
    private int enemiesToSpawn;
    private int enemiesSpawnedInThisWave = 0;

    private PlayerHealth playerHealth;
    private bool bossSpawned = false;
    private bool isWaitingForNextWave = false;

    [SerializeField] private GameEndStats gameStats;
    private List<GameObject> activeEnemies = new List<GameObject>();

    // ✅ Track the boss instance
    private GameObject bossInstance;
    private UIManager uIManager;

    private void Awake()
    {
        uIManager = FindFirstObjectByType<UIManager>();
        if (enemyPrefabs == null || enemyPrefabs.Length == 0)
        {
            Debug.LogError("No enemy prefabs assigned!");
        }

        if (waveText != null)
        {
            waveText.gameObject.SetActive(false);
            waveText.transform.position = new Vector3(Screen.width / 2, Screen.height / 2, 0);
        }

        spawnDelay = new WaitForSeconds(waveSpawnInterval);

        if (gameStats == null)
        {
            gameStats = FindFirstObjectByType<GameEndStats>();
            if (gameStats == null)
            {
                Debug.LogWarning("GameEndStats reference not found. Stats will not be tracked.");
            }
        }

        enemiesToSpawn = Mathf.CeilToInt(maxEnemiesPerWave / 5f);
    }

    private void Update()
    {
        if (playerHealth == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
                playerHealth = player.GetComponent<PlayerHealth>();
        }

        if (playerHealth != null && playerHealth.isAlive)
        {
            activeEnemies.RemoveAll(enemy => enemy == null);

            if (!isWaitingForNextWave && activeEnemies.Count == 0)
            {
                isWaitingForNextWave = true;
                StartCoroutine(SpawnNextWaveAfterDelay());
            }

            // ✅ Victory check
            if (bossSpawned && bossInstance == null)
            {
                bossSpawned = false;
                Debug.Log("Boss defeated!");

                if (uIManager != null)
                    uIManager.ShowVictoryUI();
            }
        }
    }

    private IEnumerator SpawnNextWaveAfterDelay()
    {
        yield return new WaitForSeconds(waveSpawnDelay);

        if (currentWave < maxWaves)
        {
            currentWave++;
            maxEnemiesPerWave += enemiesToSpawn;
            enemiesToSpawn = Mathf.CeilToInt(maxEnemiesPerWave / 5f);
            SpawnWave();
        }
        else if (!bossSpawned)
        {
            SpawnBoss();
            bossSpawned = true;
        }

        isWaitingForNextWave = false;
    }

    private void SpawnWave()
    {
        enemiesSpawnedInThisWave = 0;
        StartCoroutine(SpawnEnemiesOverTime());

        if (waveText != null)
        {
            waveText.text = $"Wave\n{currentWave}";
            if (waveText2 != null)
                waveText2.text = $"Wave {currentWave}/{maxWaves}";

            waveText.gameObject.SetActive(true);
            waveText.color = new Color(waveText.color.r, waveText.color.g, waveText.color.b, 1);
            StartCoroutine(FadeOutWaveText());
        }

        if (gameStats != null)
        {
            gameStats.WaveStat(currentWave, maxWaves);
        }

        Debug.Log($"Started wave {currentWave} — Spawning {maxEnemiesPerWave} total.");
    }

    private IEnumerator SpawnEnemiesOverTime()
    {
        while (enemiesSpawnedInThisWave < maxEnemiesPerWave)
        {
            for (int i = 0; i < enemiesToSpawn && enemiesSpawnedInThisWave < maxEnemiesPerWave; i++)
            {
                Vector2 spawnPos = (Vector2)transform.position + Random.insideUnitCircle.normalized * spawnDistance;
                GameObject prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
                GameObject enemy = Instantiate(prefab, spawnPos, Quaternion.identity);
                activeEnemies.Add(enemy);
                enemiesSpawnedInThisWave++;

                EnemyMovement movement = enemy.GetComponent<EnemyMovement>();
                if (movement != null)
                    movement.target = GetRandomTarget();
            }

            yield return spawnDelay;
        }

        Debug.Log($"Wave {currentWave} fully spawned.");
    }

    private void SpawnBoss()
    {
        if (bossPrefab == null)
        {
            Debug.LogError("Boss prefab is not assigned!");
            return;
        }

        Vector2 spawnPos = (Vector2)transform.position + Random.insideUnitCircle.normalized * spawnDistance;
        bossInstance = Instantiate(bossPrefab, spawnPos, Quaternion.identity);
        activeEnemies.Add(bossInstance);

        EnemyMovement movement = bossInstance.GetComponent<EnemyMovement>();
        if (movement != null)
            movement.target = GetRandomTarget();

        if (waveText != null)
        {
            waveText.text = "BOSS\nINCOMING";
            waveText.gameObject.SetActive(true);
            waveText.color = new Color(waveText.color.r, waveText.color.g, waveText.color.b, 1);
            StartCoroutine(FadeOutWaveText());
        }

        Debug.Log("Boss spawned!");
    }

    private IEnumerator FadeOutWaveText()
    {
        float elapsed = 0f;
        Color originalColor = waveText.color;

        while (elapsed < waveTextFadeTime)
        {
            float alpha = Mathf.Lerp(1f, 0f, elapsed / waveTextFadeTime);
            waveText.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
            elapsed += Time.deltaTime;
            yield return null;
        }

        waveText.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0f);
        waveText.gameObject.SetActive(false);
    }

    private Transform GetRandomTarget()
    {
        if (targets == null || targets.Length == 0)
        {
            Debug.LogWarning("No targets assigned.");
            return null;
        }

        return targets[Random.Range(0, targets.Length)];
    }
}
