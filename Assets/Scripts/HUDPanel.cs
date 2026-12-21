using TMPro;
using UnityEngine;

public class HUDPanel : MonoBehaviour
{
    // HUDPanel.cs  (on HUDPanel)
    [SerializeField] TMP_Text scoreLabel, highScoreLabel;

    void Start()
    {
        GameManager.Instance.ScoreChanged += Refresh;
        Refresh(GameManager.Instance.Score, GameManager.Instance.HighScore); // show current values immediately
    }
    void OnDestroy() => GameManager.Instance.ScoreChanged -= Refresh;

    void Refresh(int score, int high)
    {
        scoreLabel.text = $"Score: {score.ToString()}";
        highScoreLabel.text = $"High Score: {high.ToString()}";
    }
}
