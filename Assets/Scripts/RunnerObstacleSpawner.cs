using UnityEngine;

public class RunnerObstacleSpawner : MonoBehaviour
{
    [Header("Spawn")]
    public float firstSpawnDistance = 18f;
    public float spawnDistance = 28f;
    public float minSpawnInterval = 0.45f;
    public float maxSpawnInterval = 1.1f;
    public float laneWidth = 2.5f;
    public float heightAboveGround = 1.05f;

    [Header("Obstacle Size")]
    public Vector3 obstacleSize = new Vector3(1.65f, 2.0f, 1.65f);

    private float nextSpawnTime;
    private bool seededInitialObstacles;
    private Transform playerTransform;

    private void Start()
    {
        CachePlayer();
        nextSpawnTime = 0f;

        if (RunnerGameManager.Instance != null)
        {
            RunnerGameManager.Instance.GameStarted += ResetRun;
        }
    }

    private void OnDestroy()
    {
        if (RunnerGameManager.Instance != null)
        {
            RunnerGameManager.Instance.GameStarted -= ResetRun;
        }
    }

    public void ResetRun()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Object.Destroy(transform.GetChild(i).gameObject);
        }

        seededInitialObstacles = false;
        nextSpawnTime = 0f;
        CachePlayer();
    }

    private void CachePlayer()
    {
        RunnerPlayer player = Object.FindObjectOfType<RunnerPlayer>();
        playerTransform = player != null ? player.transform : null;
    }

    private float GetPlayerZ()
    {
        if (playerTransform == null)
        {
            CachePlayer();
        }

        return playerTransform != null ? playerTransform.position.z : 0f;
    }

    private void Update()
    {
        if (RunnerGameManager.Instance == null || !RunnerGameManager.Instance.IsPlaying || RunnerGameManager.Instance.IsGameOver)
        {
            return;
        }

        if (!seededInitialObstacles)
        {
            SeedInitialObstacles();
            seededInitialObstacles = true;
            ScheduleNextSpawn();
            return;
        }

        if (Time.time < nextSpawnTime)
        {
            return;
        }

        SpawnObstacle(spawnDistance);
        ScheduleNextSpawn();
    }

    private void SeedInitialObstacles()
    {
        SpawnObstacle(firstSpawnDistance);
        SpawnObstacle(firstSpawnDistance + 8f);
        SpawnObstacle(firstSpawnDistance + 16f);
    }

    private void ScheduleNextSpawn()
    {
        float difficulty = RunnerGameManager.Instance != null
            ? Mathf.InverseLerp(8f, 22f, RunnerGameManager.Instance.ScrollSpeed)
            : 0f;

        float interval = Mathf.Lerp(maxSpawnInterval, minSpawnInterval, difficulty);
        nextSpawnTime = Time.time + interval;
    }

    private void SpawnObstacle(float distanceAheadOfPlayer)
    {
        int lane = Random.Range(0, 3);
        float x = (lane - 1) * laneWidth;
        float z = GetPlayerZ() + distanceAheadOfPlayer;
        Vector3 position = new Vector3(x, heightAboveGround, z);
        RunnerObstacleBuilder.Build(position, transform, obstacleSize);
    }
}
