using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameManager Instance { get; private set; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private Text scoreText;
    [SerializeField] private Text highScoreText;

    private int score;
    private int highScore;

    public int Score
    {
        get { return score; }
        set
        {
            score = value;
            scoreText.text = score.ToString();
            if (score > highScore)
            {
                highScore = score;
                highScoreText.text = "High Score: " + highScore.ToString();
            }
        }
    }

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        highScore = SaveSystem.Load().highScore;      // load saved value
        highScoreText.text = highScore.ToString();
        Score = 0;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void GameOver()
    {
        SaveSystem.Save(new SaveData { highScore = highScore });
    }


}
