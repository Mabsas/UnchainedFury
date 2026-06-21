using System;
using UnityEngine;
using System.Collections;

[System.Serializable]
public class Wave
{
    public string name = "Wave";
    public GameObject enemyPrefab;
    public int count = 7;
    public float interval = 5f;   // seconds between spawns in this wave
}

public class WaveManager : MonoBehaviour
{
    [Header("Spawn Points")]
    public Transform[] spawnPoints;

    [Header("Waves")]
    public Wave[] waves;
    public float interWaveDelay = 2f;    // delay between waves
    public bool jitterSpawn = true;
    public float jitterX = 0.6f;         // small horizontal offset to avoid stacking

    [Header("Safety (optional)")]
    public float killBelowY = -50f;      // auto-clean falling enemies so waves can finish

    [Header("Start Options")]
    public bool autoStartOnPlay = false; // if true, begins on Start()

    // >>> NEW: lets other systems (goal/cutscene) know you’re done
    public event Action AllWavesCleared;

    private bool _started = false;
    private Coroutine _runner;

    void Start()
    {
        if (autoStartOnPlay) BeginWaves();
    }

    /// <summary>Call this from a trigger/zone to start the waves once.</summary>
    public void BeginWaves()
    {
        if (_started) return;
        _started = true;

        if (_runner != null) StopCoroutine(_runner);
        _runner = StartCoroutine(RunWaves());
    }

    IEnumerator RunWaves()
    {
        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogWarning("WaveManager: add spawn points.");
            yield break;
        }

        for (int w = 0; w < waves.Length; w++)
        {
            // Spawn this wave
            yield return StartCoroutine(SpawnWave(waves[w]));

            // Wait until all enemies are gone
            yield return new WaitUntil(() => GameObject.FindGameObjectsWithTag("Enemy").Length == 0);

            // Pause before the next wave (if any)
            if (w < waves.Length - 1)
                yield return new WaitForSeconds(interWaveDelay);
        }

        Debug.Log("All waves finished!");
        // >>> NEW: signal LevelFlowManager (or anything else) that we’re done
        AllWavesCleared?.Invoke();
    }

    IEnumerator SpawnWave(Wave wave)
    {
        if (!wave.enemyPrefab)
        {
            Debug.LogWarning($"WaveManager: '{wave.name}' has no enemy prefab assigned.");
            yield break;
        }

        for (int i = 0; i < wave.count; i++)
        {
            int r = UnityEngine.Random.Range(0, spawnPoints.Length);
            Vector3 p = spawnPoints[r].position;

            if (jitterSpawn)
                p.x += UnityEngine.Random.Range(-jitterX, jitterX);

            Instantiate(wave.enemyPrefab, p, Quaternion.identity);

            if (i < wave.count - 1)
                yield return new WaitForSeconds(wave.interval);
        }
    }

    void Update()
    {
        // Optional cleanup so a fallen enemy doesn't stall the wave
        if (killBelowY < 99999f)
        {
            var enemies = GameObject.FindGameObjectsWithTag("Enemy");
            for (int i = 0; i < enemies.Length; i++)
            {
                if (enemies[i] && enemies[i].transform.position.y < killBelowY)
                    Destroy(enemies[i]);
            }
        }
    }
}
