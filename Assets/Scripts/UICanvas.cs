using System;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UICanvas : MonoBehaviour
{
    //[SerializeField] private TMP_Text scoreLabel;
    //[SerializeField] private TMP_Text highScoreLabel;
    //[SerializeField] private TMP_Text finalScoreLabel;

    [SerializeField] private CanvasGroup hudPanel;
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

        ShowInstant(hudPanel);
        HideInstant(pausePanel);
        HideInstant(winPanel);
        HideInstant(gameOverPanel);

    }

    private void OnDestroy()
    {
        fadeCts?.Cancel();
        fadeCts?.Dispose();
        if (GameManager.Instance == null) return;
        GameManager.Instance.StateChanged -= OnStateChanged;
    }


    private void OnStateChanged(GameState state)
    {
        switch (state)
        {
            case GameState.Paused:
                ShowInstant(pausePanel);
                break;
            case GameState.Playing:
                HideInstant(pausePanel);
                break;
            case GameState.Victory:
            case GameState.GameOver:
                HideInstant(pausePanel);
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

    private static void ShowInstant(CanvasGroup panel)
    {
        panel.alpha = 1f;
        SetInteractive(panel, true);
        panel.gameObject.SetActive(true);
    }

    private static void SetInteractive(CanvasGroup panel, bool on)
    {
        panel.interactable = on;
        panel.blocksRaycasts = on;
    }
}