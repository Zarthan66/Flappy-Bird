using System;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    private bool isGameOver = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private Text scoreLabel;
    [SerializeField] private Text highScoreLabel;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private CanvasGroup gameOverCanvasGroup;
    [SerializeField] private CanvasGroup winCanvasGroup;
    [SerializeField] private CanvasGroup pauseCanvasGroup;
    [SerializeField] private Text finalScoreLabel;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Player player;
    [SerializeField] private float gameOverDelay = 0.4f;
    [SerializeField] private float fadeDuration = 0.5f;
    [SerializeField] private int scoreGain;

    [SerializeField] private int score;
    [SerializeField] private int highScore;



    public int Score
    {
        get { return score; }
        set
        {
            score = value;
            scoreLabel.text = "Score: " + score.ToString();
            if (score > highScore)
            {
                highScore = score;
                highScoreLabel.text = "High Score: " + highScore.ToString();
            }
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        if(mainMenuButton != null)
            mainMenuButton.onClick.AddListener(BackToMainMenu);
        if(restartButton != null)
            restartButton.onClick.AddListener(RestartGame);

        if (gameOverCanvasGroup != null)
        {
            gameOverCanvasGroup.alpha = 0f;
            gameOverCanvasGroup.gameObject.SetActive(false);
        }

        highScore = SaveSystem.Load().highScore;      // load saved value
        highScoreLabel.text = "High Score: " + highScore.ToString();
        Score = 0;
    }

    // Update is called once per frame
    void Update()
    {
        CheckKillZone();
    }

    bool IsInCameraView(Camera cam, Vector3 targetPos)
    {
        Vector3 vp = cam.WorldToViewportPoint(targetPos);
        return vp.z > 0f && vp.x >= 0f && vp.x <= 1f && vp.y >= 0f && vp.y <= 1f;
    }

    public bool GameOver
    {
        get { return isGameOver; }
        set
        {
            if (isGameOver == value) return; // prevents triggering twice (e.g., pipe + ground)
            isGameOver = value;
            if (isGameOver)
            {
                SaveSystem.Save(new SaveData { highScore = highScore });
                _ = ShowGameOverAsync();
            }
        }
    }

    private void CheckKillZone()
    {
        if (!IsInCameraView(mainCamera, player.transform.position))
        {
            GameManager.Instance.GameOver = true;
        }
    }

    private async Awaitable ShowGameOverAsync()
    {
        var cancellationToken = destroyCancellationToken;

        try
        {
            await WaitUnscaledAsync(gameOverDelay, cancellationToken);

            if (finalScoreLabel != null)
                finalScoreLabel.text = "Final Score: " + score;

            if (gameOverCanvasGroup != null)
            {
                gameOverCanvasGroup.alpha = 0f;
                gameOverCanvasGroup.interactable = false;
                gameOverCanvasGroup.blocksRaycasts = false;
                gameOverCanvasGroup.gameObject.SetActive(true);

                await WaitUnscaledAsync(fadeDuration, cancellationToken , gameOverCanvasGroup);

                gameOverCanvasGroup.alpha = 1f;
                gameOverCanvasGroup.interactable = true;
                gameOverCanvasGroup.blocksRaycasts = true;
            }
        }
        catch (OperationCanceledException)
        {
            // GameManager was destroyed or Play Mode stopped mid-transition
        }
    }

    private async Awaitable WaitUnscaledAsync(float duration, CancellationToken cancellationToken, CanvasGroup fadeTarget = null)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            await Awaitable.NextFrameAsync(cancellationToken);
            elapsed += Time.unscaledDeltaTime;
            if (fadeTarget != null)
                fadeTarget.alpha = Mathf.Clamp01(elapsed / duration);
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void AddScore()
    {
        if (!isGameOver)
        {
            Score += scoreGain;
        }
    }

    public void BackToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }


}
