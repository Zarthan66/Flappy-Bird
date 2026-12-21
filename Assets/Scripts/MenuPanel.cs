using System;
using TMPro;    
using UnityEngine;
using UnityEngine.UI;

public class MenuPanel : MonoBehaviour
{
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private Button settingButton;
    [SerializeField] private Button continueButton;
    [SerializeField] private TMP_Text finalScoreLabel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var gm = GameManager.Instance;
       
        if (restartButton != null)
            restartButton.onClick.AddListener(GameManager.Instance.RestartGame);
        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(GameManager.Instance.BackToMainMenu);
        //if (settingButton != null)
        //    settingButton.onClick.AddListener(GameManager.Instance.OpenSettings);
        if (continueButton != null)
                continueButton.onClick.AddListener(GameManager.Instance.TogglePause);

        if(finalScoreLabel != null)
            finalScoreLabel.text = $"Final Score: {gm.Score.ToString()}";
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
