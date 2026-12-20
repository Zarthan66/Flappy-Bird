using TMPro;
using UnityEngine;

public class HUDPanel : MonoBehaviour
{
    // HUDPanel.cs  (on HUDPanel)
    [SerializeField] TMP_Text scoreLabel, highScoreLabel;

    void OnEnable()
    {
        GameManager.Instance.ScoreChanged += Refresh;
        Refresh(GameManager.Instance.Score, GameManager.Instance.HighScore); // show current values immediately
    }
    void OnDisable() => GameManager.Instance.ScoreChanged -= Refresh;

    void Refresh(int score, int high)
    {
        scoreLabel.text = score.ToString();
        highScoreLabel.text = high.ToString();
    }
}
