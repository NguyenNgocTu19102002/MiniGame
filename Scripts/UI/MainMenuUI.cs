using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// UI cho Main Menu
/// Quản lý các nút và chức năng trong menu chính
/// </summary>
public class MainMenuUI : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainPanel;
    public GameObject settingsPanel;
    public GameObject creditsPanel;

    [Header("Main Menu Buttons")]
    public Button newGameButton;
    public Button continueButton;
    public Button settingsButton;
    public Button creditsButton;
    public Button quitButton;

    [Header("Settings")]
    public Slider masterVolumeSlider;
    public Slider musicVolumeSlider;
    public Slider sfxVolumeSlider;
    public Button backFromSettingsButton;

    [Header("Credits")]
    public Button backFromCreditsButton;

    [Header("Title")]
    public TMP_Text titleText;
    public TMP_Text subtitleText;

    void Start()
    {
        // Khởi tạo UI
        InitializeUI();
        
        // Bind các sự kiện button
        BindButtons();

        // Kiểm tra có save game không
        CheckContinueButton();
    }

    /// <summary>
    /// Khởi tạo UI ban đầu
    /// </summary>
    private void InitializeUI()
    {
        // Hiện main panel, ẩn các panel khác
        if (mainPanel != null) mainPanel.SetActive(true);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (creditsPanel != null) creditsPanel.SetActive(false);

        // Set tiêu đề
        if (titleText != null)
            titleText.text = "Cuộc Đời Chúa Giê-su";
        
        if (subtitleText != null)
            subtitleText.text = "Hành trình theo Kinh Thánh";

        // Load volume settings vào sliders
        LoadVolumeSliders();
    }

    /// <summary>
    /// Bind các sự kiện cho buttons
    /// </summary>
    private void BindButtons()
    {
        // Main Menu
        if (newGameButton != null)
            newGameButton.onClick.AddListener(OnNewGameClicked);
        
        if (continueButton != null)
            continueButton.onClick.AddListener(OnContinueClicked);
        
        if (settingsButton != null)
            settingsButton.onClick.AddListener(OnSettingsClicked);
        
        if (creditsButton != null)
            creditsButton.onClick.AddListener(OnCreditsClicked);
        
        if (quitButton != null)
            quitButton.onClick.AddListener(OnQuitClicked);

        // Settings
        if (backFromSettingsButton != null)
            backFromSettingsButton.onClick.AddListener(OnBackFromSettings);

        // Credits
        if (backFromCreditsButton != null)
            backFromCreditsButton.onClick.AddListener(OnBackFromCredits);

        // Volume Sliders
        if (masterVolumeSlider != null)
            masterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeChanged);
        
        if (musicVolumeSlider != null)
            musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
        
        if (sfxVolumeSlider != null)
            sfxVolumeSlider.onValueChanged.AddListener(OnSFXVolumeChanged);
    }

    /// <summary>
    /// Kiểm tra và bật/tắt nút Continue
    /// </summary>
    private void CheckContinueButton()
    {
        if (continueButton != null && GameManager.Instance != null)
        {
            continueButton.interactable = GameManager.Instance.HasSaveGame();
        }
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

    // ===== Button Handlers =====

    private void OnNewGameClicked()
    {
        PlayButtonSound();
        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartNewGame();
        }
    }

    private void OnContinueClicked()
    {
        PlayButtonSound();
        if (GameManager.Instance != null)
        {
            GameManager.Instance.LoadGame();
        }
    }

    private void OnSettingsClicked()
    {
        PlayButtonSound();
        if (mainPanel != null) mainPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    private void OnCreditsClicked()
    {
        PlayButtonSound();
        if (mainPanel != null) mainPanel.SetActive(false);
        if (creditsPanel != null) creditsPanel.SetActive(true);
    }

    private void OnQuitClicked()
    {
        PlayButtonSound();
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }

    private void OnBackFromSettings()
    {
        PlayButtonSound();
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (mainPanel != null) mainPanel.SetActive(true);
    }

    private void OnBackFromCredits()
    {
        PlayButtonSound();
        if (creditsPanel != null) creditsPanel.SetActive(false);
        if (mainPanel != null) mainPanel.SetActive(true);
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
}

