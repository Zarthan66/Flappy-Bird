using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public enum GameState { Playing, Victory, GameOver, Paused }

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public GameState CurrentState { get; private set; } = GameState.Playing;

    public event Action<GameState> StateChanged;
    public event Action<int, int> ScoreChanged; // score, highScore

    [SerializeField] private Camera mainCamera;
    [SerializeField] private Player player;
    [SerializeField] private int scoreGain = 1;

    
    public int Score { get; private set; }
    public int HighScore { get; private set; }
    public bool IsEnded => CurrentState is GameState.Victory or GameState.GameOver;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        HighScore = SaveSystem.Load().highScore;
        Time.timeScale = 1f;
    }

    private void Update()
    {
        if(player == null) return;

        if (CurrentState == GameState.Playing && !IsInCameraView(player.transform.position))
            SetState(GameState.GameOver);
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            GameManager.Instance.TogglePause();
        }
    }

    public void SetState(GameState newState)
    {
        if (CurrentState == newState || IsEnded) return; // no repeats, end state is final
        CurrentState = newState;
        Time.timeScale = newState == GameState.Paused ? 0f : 1f;

        if (IsEnded)
            SaveSystem.Save(new SaveData { highScore = HighScore });

        StateChanged?.Invoke(newState);
    }

    public void TogglePause()
    {
        if (CurrentState == GameState.Playing) SetState(GameState.Paused);
        else if (CurrentState == GameState.Paused) SetState(GameState.Playing);
    }

    public void AddScore()
    {
        if (CurrentState != GameState.Playing) return;
        Score += scoreGain;
        if (Score > HighScore) HighScore = Score;
        ScoreChanged?.Invoke(Score, HighScore);
    }

    public void RestartGame() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    public void BackToMainMenu() => SceneManager.LoadScene("FlappyMainMenu");

    public void LoadScene(string sceneName) => SceneManager.LoadScene(sceneName);

    public void QuitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }

    private bool IsInCameraView(Vector3 pos)
    {
        Vector3 vp = mainCamera.WorldToViewportPoint(pos);
        return vp.z > 0f && vp.x is >= 0f and <= 1f && vp.y is >= 0f and <= 1f;
    }
}