using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;    

public class MenuPanel : MonoBehaviour
{
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private Button settingButton;
    [SerializeField] private Button continueButton;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (restartButton != null)
            restartButton.onClick.AddListener(GameManager.Instance.RestartGame);
        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(GameManager.Instance.BackToMainMenu);
        //if (settingButton != null)
        //    settingButton.onClick.AddListener(GameManager.Instance.OpenSettings);
        if (continueButton != null)
                continueButton.onClick.AddListener(GameManager.Instance.TogglePause);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
