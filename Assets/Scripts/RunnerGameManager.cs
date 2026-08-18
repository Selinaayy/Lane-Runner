using UnityEngine;

public class RunnerGameManager : MonoBehaviour
{
    public static RunnerGameManager Instance { get; private set; }

    [Header("Speed")]
    public float startScrollSpeed = 8f;
    public float maxScrollSpeed = 22f;
    public float speedIncreasePerSecond = 0.35f;
    public float comboSpeedBonus = 1.8f;
    public int comboThreshold = 3;

    public float ScrollSpeed { get; private set; }
    public float ComboSpeedBonus { get; private set; }
    public int ConsecutiveDodges { get; private set; }
    public float Score { get; private set; }
    public int BestScore { get; private set; }
    public bool WasNewRecord { get; private set; }
    public int MaxLives { get; private set; } = 3;
    public int CurrentLives { get; private set; } = 3;
    public bool IsPlaying { get; private set; }
    public bool IsGameOver { get; private set; }

    public event System.Action GameStarted;
    public event System.Action GameOver;
    public event System.Action ScoreChanged;
    public event System.Action LivesChanged;
    public event System.Action BestScoreChanged;
    public event System.Action ComboTriggered;

    private const string BestScoreKey = "RunnerBestScore";
    private float elapsedTime;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        LoadBestScore();
    }

    private void Start()
    {
        BeginRun();
    }

    private void Update()
    {
        if (!IsPlaying || IsGameOver)
        {
            return;
        }

        elapsedTime += Time.deltaTime;
        ScrollSpeed = Mathf.Min(maxScrollSpeed, startScrollSpeed + speedIncreasePerSecond * elapsedTime + ComboSpeedBonus);
        Score += ScrollSpeed * Time.deltaTime;
        ScoreChanged?.Invoke();
    }

    public void BeginRun()
    {
        Time.timeScale = 1f;
        IsPlaying = true;
        IsGameOver = false;
        ScrollSpeed = startScrollSpeed;
        Score = 0f;
        elapsedTime = 0f;
        ConsecutiveDodges = 0;
        ComboSpeedBonus = 0f;

        ResetPlayerPosition();

        CurrentLives = MaxLives;
        WasNewRecord = false;
        ScoreChanged?.Invoke();
        BestScoreChanged?.Invoke();
        LivesChanged?.Invoke();
        GameStarted?.Invoke();
    }

    private void LoadBestScore()
    {
        BestScore = PlayerPrefs.GetInt(BestScoreKey, 0);
    }

    private void TryUpdateBestScore()
    {
        int currentScore = GetScoreInt();
        WasNewRecord = currentScore > BestScore;

        if (WasNewRecord)
        {
            BestScore = currentScore;
            PlayerPrefs.SetInt(BestScoreKey, BestScore);
            PlayerPrefs.Save();
            BestScoreChanged?.Invoke();
        }
    }

    private static void ResetPlayerPosition()
    {
        RunnerPlayer player = Object.FindObjectOfType<RunnerPlayer>();
        if (player == null)
        {
            return;
        }

        player.transform.position = new Vector3(0f, 1f, 0f);
    }

    public void RegisterDodge()
    {
        if (IsGameOver || !IsPlaying)
        {
            return;
        }

        ConsecutiveDodges++;

        if (ConsecutiveDodges < comboThreshold)
        {
            return;
        }

        ConsecutiveDodges = 0;
        ComboSpeedBonus = Mathf.Min(8f, ComboSpeedBonus + comboSpeedBonus);
        ComboTriggered?.Invoke();
    }

    public void TakeDamage()
    {
        if (IsGameOver || !IsPlaying || CurrentLives <= 0)
        {
            return;
        }

        ConsecutiveDodges = 0;
        CurrentLives--;
        LivesChanged?.Invoke();

        if (CurrentLives <= 0)
        {
            EndRun();
        }
    }

    public void EndRun()
    {
        if (IsGameOver)
        {
            return;
        }

        IsGameOver = true;
        IsPlaying = false;
        TryUpdateBestScore();
        GameOver?.Invoke();
    }

    public void Restart()
    {
        ClearObstacles();
        RunnerBootstrap.RefreshRoadMaterials();
        RunnerObstacleSpawner spawner = Object.FindObjectOfType<RunnerObstacleSpawner>();
        if (spawner != null)
        {
            spawner.ResetRun();
        }

        BeginRun();
    }

    private static void ClearObstacles()
    {
        RunnerObstacle[] obstacles = Object.FindObjectsOfType<RunnerObstacle>();
        for (int i = 0; i < obstacles.Length; i++)
        {
            if (obstacles[i] != null)
            {
                Object.Destroy(obstacles[i].gameObject);
            }
        }
    }

    public int GetScoreInt()
    {
        return Mathf.FloorToInt(Score);
    }
}
