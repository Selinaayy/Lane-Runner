using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class RunnerUI : MonoBehaviour
{
    private static readonly Color ComboTextColor = new Color(1f, 0.92f, 0.15f);
    private static readonly Color ComboOutlineColor = new Color(1f, 0.45f, 0.05f);

    private Text scoreText;
    private Text bestScoreText;
    private Text comboText;
    private GameObject gameOverPanel;
    private Text finalScoreText;
    private GameObject[] heartObjects;
    private Coroutine comboRoutine;

    private void Awake()
    {
        TryAutoBindFromScene();
    }

    private void Start()
    {
        TryAutoBindFromScene();
        Subscribe();
        RefreshScore();
        RefreshBestScore();
        RefreshLives();
        HideGameOver();
        HideComboText();
    }

    public void Bind(Text scoreLabel, Text bestLabel, Text comboLabel, GameObject panel, Text finalLabel, GameObject[] hearts)
    {
        scoreText = scoreLabel;
        bestScoreText = bestLabel;
        comboText = comboLabel;
        gameOverPanel = panel;
        finalScoreText = finalLabel;
        heartObjects = hearts;

        Subscribe();
        RefreshScore();
        RefreshBestScore();
        RefreshLives();
        HideGameOver();
        HideComboText();
    }

    public void BindHearts(GameObject[] hearts)
    {
        heartObjects = hearts;
        Subscribe();
        RefreshLives();
    }

    private void TryAutoBindFromScene()
    {
        if (scoreText == null)
        {
            GameObject scoreObject = GameObject.Find("ScoreText");
            scoreText = scoreObject != null ? scoreObject.GetComponent<Text>() : null;
        }

        if (bestScoreText == null)
        {
            GameObject bestScoreObject = GameObject.Find("BestScoreText");
            bestScoreText = bestScoreObject != null ? bestScoreObject.GetComponent<Text>() : null;
        }

        if (comboText == null)
        {
            GameObject comboObject = GameObject.Find("ComboText");
            comboText = comboObject != null ? comboObject.GetComponent<Text>() : null;
        }

        if (gameOverPanel == null)
        {
            Transform panel = GameObject.Find("RunnerCanvas")?.transform.Find("GameOverPanel");
            gameOverPanel = panel != null ? panel.gameObject : null;
        }

        if (finalScoreText == null && gameOverPanel != null)
        {
            Transform finalScore = gameOverPanel.transform.Find("FinalScore");
            finalScoreText = finalScore != null ? finalScore.GetComponent<Text>() : null;
        }

        if (heartObjects == null || heartObjects.Length == 0)
        {
            Transform heartsPanel = GameObject.Find("RunnerCanvas")?.transform.Find("HeartsPanel");
            if (heartsPanel != null)
            {
                heartObjects = new GameObject[heartsPanel.childCount];
                for (int i = 0; i < heartsPanel.childCount; i++)
                {
                    heartObjects[i] = heartsPanel.GetChild(i).gameObject;
                }
            }
        }

        WireRestartButton();
    }

    private void WireRestartButton()
    {
        if (gameOverPanel == null)
        {
            return;
        }

        Transform buttonTransform = gameOverPanel.transform.Find("RestartButton");
        if (buttonTransform == null)
        {
            return;
        }

        Button button = buttonTransform.GetComponent<Button>();
        if (button == null)
        {
            return;
        }

        button.onClick.RemoveListener(OnRestartClicked);
        button.onClick.AddListener(OnRestartClicked);
    }

    private void Subscribe()
    {
        if (RunnerGameManager.Instance == null)
        {
            return;
        }

        RunnerGameManager.Instance.ScoreChanged -= RefreshScore;
        RunnerGameManager.Instance.BestScoreChanged -= RefreshBestScore;
        RunnerGameManager.Instance.LivesChanged -= RefreshLives;
        RunnerGameManager.Instance.GameOver -= ShowGameOver;
        RunnerGameManager.Instance.GameStarted -= OnGameStarted;
        RunnerGameManager.Instance.ComboTriggered -= ShowCombo;

        RunnerGameManager.Instance.ScoreChanged += RefreshScore;
        RunnerGameManager.Instance.BestScoreChanged += RefreshBestScore;
        RunnerGameManager.Instance.LivesChanged += RefreshLives;
        RunnerGameManager.Instance.GameOver += ShowGameOver;
        RunnerGameManager.Instance.GameStarted += OnGameStarted;
        RunnerGameManager.Instance.ComboTriggered += ShowCombo;
    }

    private void OnDestroy()
    {
        if (RunnerGameManager.Instance != null)
        {
            RunnerGameManager.Instance.ScoreChanged -= RefreshScore;
            RunnerGameManager.Instance.BestScoreChanged -= RefreshBestScore;
            RunnerGameManager.Instance.LivesChanged -= RefreshLives;
            RunnerGameManager.Instance.GameOver -= ShowGameOver;
            RunnerGameManager.Instance.GameStarted -= OnGameStarted;
            RunnerGameManager.Instance.ComboTriggered -= ShowCombo;
        }
    }

    private void OnGameStarted()
    {
        HideGameOver();
        HideComboText();
    }

    private void ShowCombo()
    {
        if (comboRoutine != null)
        {
            StopCoroutine(comboRoutine);
        }

        comboRoutine = StartCoroutine(ShowComboRoutine());
    }

    private IEnumerator ShowComboRoutine()
    {
        if (comboText == null)
        {
            yield break;
        }

        comboText.text = "COMBO!";
        comboText.gameObject.SetActive(true);

        yield return new WaitForSeconds(1f);

        HideComboText();
        comboRoutine = null;
    }

    private void HideComboText()
    {
        if (comboText != null)
        {
            comboText.gameObject.SetActive(false);
        }
    }

    private void RefreshLives()
    {
        if (heartObjects == null || heartObjects.Length == 0)
        {
            return;
        }

        int lives = RunnerGameManager.Instance != null
            ? RunnerGameManager.Instance.CurrentLives
            : 3;

        for (int i = 0; i < heartObjects.Length; i++)
        {
            if (heartObjects[i] != null)
            {
                heartObjects[i].SetActive(i < lives);
            }
        }
    }

    private void RefreshScore()
    {
        if (scoreText == null || RunnerGameManager.Instance == null)
        {
            return;
        }

        scoreText.text = "Score: " + RunnerGameManager.Instance.GetScoreInt();
    }

    private void RefreshBestScore()
    {
        if (bestScoreText == null || RunnerGameManager.Instance == null)
        {
            return;
        }

        bestScoreText.text = "Best: " + RunnerGameManager.Instance.BestScore;
    }

    private void ShowGameOver()
    {
        HideComboText();

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        if (finalScoreText != null && RunnerGameManager.Instance != null)
        {
            int score = RunnerGameManager.Instance.GetScoreInt();
            int best = RunnerGameManager.Instance.BestScore;

            if (RunnerGameManager.Instance.WasNewRecord)
            {
                finalScoreText.text = "Score: " + score + "\nNEW BEST: " + best;
            }
            else
            {
                finalScoreText.text = "Score: " + score + "\nBest: " + best;
            }
        }

        RefreshBestScore();
    }

    private void HideGameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    public void OnRestartClicked()
    {
        RunnerGameManager.Instance?.Restart();
    }
}
