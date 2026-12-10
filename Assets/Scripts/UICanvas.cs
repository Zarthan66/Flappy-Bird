using System;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;

public class UICanvas : MonoBehaviour
{
    [SerializeField] private Text scoreLabel;
    [SerializeField] private Text highScoreLabel;
    [SerializeField] private Text finalScoreLabel;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private CanvasGroup pausePanel;
    [SerializeField] private CanvasGroup winPanel;
    [SerializeField] private CanvasGroup gameOverPanel;
    [SerializeField] private float endStateDelay = 0.4f;
    [SerializeField] private float fadeDuration = 0.5f;

    private CancellationTokenSource fadeCts;

    private void Start()
    {
        var gm = GameManager.Instance;
        gm.StateChanged += OnStateChanged;
        gm.ScoreChanged += OnScoreChanged;

        restartButton.onClick.AddListener(gm.RestartGame);
        mainMenuButton.onClick.AddListener(gm.BackToMainMenu);

        HideInstant(pausePanel);
        HideInstant(winPanel);
        HideInstant(gameOverPanel);
        OnScoreChanged(gm.Score, gm.HighScore);
    }

    private void OnDestroy()
    {
        fadeCts?.Cancel();
        fadeCts?.Dispose();
        if (GameManager.Instance == null) return;
        GameManager.Instance.StateChanged -= OnStateChanged;
        GameManager.Instance.ScoreChanged -= OnScoreChanged;
    }

    private void OnScoreChanged(int score, int highScore)
    {
        scoreLabel.text = "Score: " + score;
        highScoreLabel.text = "High Score: " + highScore;
    }

    private void OnStateChanged(GameState state)
    {
        switch (state)
        {
            case GameState.Paused:
                _ = FadePanelAsync(pausePanel, true, 0f);
                break;
            case GameState.Playing:
                _ = FadePanelAsync(pausePanel, false, 0f);
                break;
            case GameState.Victory:
            case GameState.GameOver:
                HideInstant(pausePanel);
                finalScoreLabel.text = "Final Score: " + GameManager.Instance.Score;
                _ = FadePanelAsync(state == GameState.Victory ? winPanel : gameOverPanel, true, endStateDelay);
                break;
        }
    }

    // Only one fade runs at a time: starting a new one cancels the previous (e.g. quick pause/unpause)
    private async Awaitable FadePanelAsync(CanvasGroup panel, bool show, float delay)
    {
        fadeCts?.Cancel();
        fadeCts?.Dispose();
        fadeCts = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
        var token = fadeCts.Token;

        SetInteractive(panel, false);
        if (show && !panel.gameObject.activeSelf)
        {
            panel.alpha = 0f;
            panel.gameObject.SetActive(true);
        }

        try
        {
            for (float t = 0f; t < delay; t += Time.unscaledDeltaTime)
                await Awaitable.NextFrameAsync(token);

            float start = panel.alpha, target = show ? 1f : 0f;
            for (float t = 0f; t < fadeDuration; t += Time.unscaledDeltaTime)
            {
                panel.alpha = Mathf.Lerp(start, target, t / fadeDuration);
                await Awaitable.NextFrameAsync(token);
            }
            panel.alpha = target;

            if (show) SetInteractive(panel, true);
            else panel.gameObject.SetActive(false);
        }
        catch (OperationCanceledException) { }
    }

    private static void HideInstant(CanvasGroup panel)
    {
        panel.alpha = 0f;
        SetInteractive(panel, false);
        panel.gameObject.SetActive(false);
    }

    private static void SetInteractive(CanvasGroup panel, bool on)
    {
        panel.interactable = on;
        panel.blocksRaycasts = on;
    }
}