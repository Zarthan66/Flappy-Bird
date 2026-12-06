using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    private bool isGameOver = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private Text scoreLabel;
    [SerializeField] private Text highScoreLabel;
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
        highScore = SaveSystem.Load().highScore;      // load saved value
        highScoreLabel.text = "High Score: " + highScore.ToString();
        Score = 0;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public bool GameOver
    {
        get { return isGameOver; }
        set
        {
            isGameOver = value;
            if (isGameOver)
            {
                SaveSystem.Save(new SaveData { highScore = highScore });
            }
        }
    }

    public void AddScore()
    {
        if (!isGameOver)
        {
            Score += scoreGain;
        }
    }



}
