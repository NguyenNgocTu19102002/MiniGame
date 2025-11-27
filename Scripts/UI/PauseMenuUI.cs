using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// UI cho Pause Menu
/// Hiện khi nhấn Escape trong game
/// </summary>
public class PauseMenuUI : MonoBehaviour
{
    [Header("Panels")]
    public GameObject pausePanel;
    public GameObject settingsPanel;

    [Header("Pause Menu Buttons")]
    public Button resumeButton;
    public Button settingsButton;
    public Button mainMenuButton;
    public Button quitButton;

    [Header("Settings")]
    public Slider masterVolumeSlider;
    public Slider musicVolumeSlider;
    public Slider sfxVolumeSlider;
    public Button backFromSettingsButton;

    [Header("Settings")]
    public KeyCode pauseKey = KeyCode.Escape;

    private bool isPaused = false;

    void Start()
    {
        // Ẩn menu ban đầu
        if (pausePanel != null) pausePanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);

        // Bind buttons
        BindButtons();
    }

    void Update()
    {
        // Toggle pause menu
        if (Input.GetKeyDown(pauseKey))
        {
            if (isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    /// <summary>
    /// Bind các sự kiện cho buttons
    /// </summary>
    private void BindButtons()
    {
        if (resumeButton != null)
            resumeButton.onClick.AddListener(Resume);
        
        if (settingsButton != null)
            settingsButton.onClick.AddListener(OpenSettings);
        
        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(GoToMainMenu);
        
        if (quitButton != null)
            quitButton.onClick.AddListener(QuitGame);

        if (backFromSettingsButton != null)
            backFromSettingsButton.onClick.AddListener(CloseSettings);

        // Volume Sliders
        if (masterVolumeSlider != null)
            masterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeChanged);
        
        if (musicVolumeSlider != null)
            musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
        
        if (sfxVolumeSlider != null)
            sfxVolumeSlider.onValueChanged.AddListener(OnSFXVolumeChanged);
    }

    /// <summary>
    /// Pause game
    /// </summary>
    public void Pause()
    {
        isPaused = true;
        Time.timeScale = 0f;
        
        if (pausePanel != null) 
            pausePanel.SetActive(true);

        // Cập nhật GameManager
        if (GameManager.Instance != null)
            GameManager.Instance.currentState = GameManager.GameState.Paused;

        // Load volume settings
        LoadVolumeSliders();

        // Hiện cursor
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    /// <summary>
    /// Resume game
    /// </summary>
    public void Resume()
    {
        isPaused = false;
        Time.timeScale = 1f;
        
        if (pausePanel != null) 
            pausePanel.SetActive(false);
        
        if (settingsPanel != null) 
            settingsPanel.SetActive(false);

        // Cập nhật GameManager
        if (GameManager.Instance != null)
            GameManager.Instance.currentState = GameManager.GameState.Playing;

        // Ẩn cursor (nếu cần)
        // Cursor.visible = false;
        // Cursor.lockState = CursorLockMode.Locked;

        PlayButtonSound();
    }

    /// <summary>
    /// Mở Settings
    /// </summary>
    public void OpenSettings()
    {
        PlayButtonSound();
        if (pausePanel != null) pausePanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    /// <summary>
    /// Đóng Settings
    /// </summary>
    public void CloseSettings()
    {
        PlayButtonSound();
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(true);
    }

    /// <summary>
    /// Quay về Main Menu
    /// </summary>
    public void GoToMainMenu()
    {
        PlayButtonSound();
        Time.timeScale = 1f;
        isPaused = false;

        // Save game trước khi thoát
        if (GameManager.Instance != null)
            GameManager.Instance.SaveGame();

        SceneManager.LoadScene("00_MainMenu");
    }

    /// <summary>
    /// Thoát game
    /// </summary>
    public void QuitGame()
    {
        PlayButtonSound();
        
        // Save game trước khi thoát
        if (GameManager.Instance != null)
            GameManager.Instance.SaveGame();

        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }

    /// <summary>
    /// Load giá trị volume vào sliders
    /// </summary>
    private void LoadVolumeSliders()
    {
        if (AudioManager.Instance != null)
        {
            if (masterVolumeSlider != null)
                masterVolumeSlider.value = AudioManager.Instance.masterVolume;
            
            if (musicVolumeSlider != null)
                musicVolumeSlider.value = AudioManager.Instance.musicVolume;
            
            if (sfxVolumeSlider != null)
                sfxVolumeSlider.value = AudioManager.Instance.sfxVolume;
        }
    }

    // ===== Volume Handlers =====

    private void OnMasterVolumeChanged(float value)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetMasterVolume(value);
    }

    private void OnMusicVolumeChanged(float value)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetMusicVolume(value);
    }

    private void OnSFXVolumeChanged(float value)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetSFXVolume(value);
    }

    /// <summary>
    /// Phát âm thanh click button
    /// </summary>
    private void PlayButtonSound()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayButtonClick();
    }

    /// <summary>
    /// Kiểm tra trạng thái pause
    /// </summary>
    public bool IsPaused()
    {
        return isPaused;
    }
}

