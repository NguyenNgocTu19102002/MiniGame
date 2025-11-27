using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

/// <summary>
/// Quản lý chuyển cảnh giữa các scene trong game
/// Hỗ trợ hiệu ứng fade và loading screen
/// </summary>
public class SceneLoader : MonoBehaviour
{
    [Header("Scene Settings")]
    public string sceneName;

    [Header("Transition Settings")]
    public float fadeOutDuration = 1f;
    public float fadeInDuration = 1f;
    public CanvasGroup fadeCanvas; // Panel đen để fade (tùy chọn)

    [Header("Loading Screen")]
    public GameObject loadingScreen;
    public UnityEngine.UI.Slider progressBar;

    public static SceneLoader Instance;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Load scene theo tên đã set trong Inspector
    /// </summary>
    public void LoadScene()
    {
        LoadScene(sceneName);
    }

    /// <summary>
    /// Load scene theo tên được truyền vào
    /// </summary>
    public void LoadScene(string name)
    {
        if (fadeCanvas != null)
        {
            StartCoroutine(LoadSceneWithFade(name));
        }
        else
        {
            SceneManager.LoadScene(name);
        }
    }

    /// <summary>
    /// Load scene với hiệu ứng fade
    /// </summary>
    private IEnumerator LoadSceneWithFade(string name)
    {
        // Fade out
        yield return StartCoroutine(Fade(0f, 1f, fadeOutDuration));

        // Load scene
        SceneManager.LoadScene(name);

        // Fade in
        yield return StartCoroutine(Fade(1f, 0f, fadeInDuration));
    }

    /// <summary>
    /// Load scene bất đồng bộ với loading screen
    /// </summary>
    public void LoadSceneAsync(string name)
    {
        StartCoroutine(LoadSceneAsyncCoroutine(name));
    }

    private IEnumerator LoadSceneAsyncCoroutine(string name)
    {
        // Hiện loading screen
        if (loadingScreen != null)
            loadingScreen.SetActive(true);

        // Fade out nếu có
        if (fadeCanvas != null)
            yield return StartCoroutine(Fade(0f, 1f, fadeOutDuration));

        // Bắt đầu load
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(name);
        asyncLoad.allowSceneActivation = false;

        // Cập nhật progress bar
        while (!asyncLoad.isDone)
        {
            float progress = Mathf.Clamp01(asyncLoad.progress / 0.9f);
            
            if (progressBar != null)
                progressBar.value = progress;

            // Khi load xong 90%, cho phép chuyển scene
            if (asyncLoad.progress >= 0.9f)
            {
                asyncLoad.allowSceneActivation = true;
            }

            yield return null;
        }

        // Ẩn loading screen
        if (loadingScreen != null)
            loadingScreen.SetActive(false);

        // Fade in nếu có
        if (fadeCanvas != null)
            yield return StartCoroutine(Fade(1f, 0f, fadeInDuration));
    }

    /// <summary>
    /// Hiệu ứng fade
    /// </summary>
    private IEnumerator Fade(float startAlpha, float endAlpha, float duration)
    {
        if (fadeCanvas == null) yield break;

        float elapsed = 0f;
        fadeCanvas.gameObject.SetActive(true);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            fadeCanvas.alpha = Mathf.Lerp(startAlpha, endAlpha, elapsed / duration);
            yield return null;
        }

        fadeCanvas.alpha = endAlpha;

        if (endAlpha == 0f)
            fadeCanvas.gameObject.SetActive(false);
    }

    /// <summary>
    /// Load scene tiếp theo trong Build Settings
    /// </summary>
    public void LoadNextScene()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int nextIndex = currentIndex + 1;

        if (nextIndex < SceneManager.sceneCountInBuildSettings)
        {
            LoadScene(SceneManager.GetSceneByBuildIndex(nextIndex).name);
        }
        else
        {
            Debug.LogWarning("Đã là scene cuối cùng!");
        }
    }

    /// <summary>
    /// Reload scene hiện tại
    /// </summary>
    public void ReloadCurrentScene()
    {
        LoadScene(SceneManager.GetActiveScene().name);
    }

    /// <summary>
    /// Quay về Main Menu
    /// </summary>
    public void LoadMainMenu()
    {
        LoadScene("00_MainMenu");
    }

    /// <summary>
    /// Thoát game
    /// </summary>
    public void QuitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}

