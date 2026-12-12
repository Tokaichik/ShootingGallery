using UnityEngine;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject _mainMenuPanel;
    [SerializeField] private GameObject _settingsPanel;
    [SerializeField] private GameObject _aboutPanel;
    [SerializeField] private GameObject _gameplay;
    [SerializeField] private GameObject _pausePanel;
    [SerializeField] private Round _round;

    private void Awake()
    {
        ShowMainMenu();
    }

    public void ShowMainMenu()
    {
        _mainMenuPanel.SetActive(true);
        _settingsPanel.SetActive(false);
        _aboutPanel.SetActive(false);
    }

    public void ShowSettings()
    {
        _mainMenuPanel.SetActive(false);
        _aboutPanel.SetActive(false);
        _settingsPanel.SetActive(true);
        
        if (_pausePanel != null) _pausePanel.SetActive(false); 
    }

    public void ShowAbout()
    {
        _mainMenuPanel.SetActive(false);
        _settingsPanel.SetActive(false);
        _aboutPanel.SetActive(true);
    }

    public void HideMenu()
    {
        _mainMenuPanel.SetActive(false);
        _settingsPanel.SetActive(false);
        _aboutPanel.SetActive(false);
    }

    public void HideSettings()
    {
        _settingsPanel.SetActive(false); 
        
        if (Time.timeScale > 0f) 
        {
            _mainMenuPanel.SetActive(true); 
        }
        else 
        {
            if (_pausePanel != null) _pausePanel.SetActive(true); 
        }
    }

    public void StartGame()
    {
        HideMenu();
        _gameplay.SetActive(true);
        _round.StartRound();
    }
}