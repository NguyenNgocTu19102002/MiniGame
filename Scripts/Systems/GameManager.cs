using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// GameManager - Quản lý trạng thái game tổng thể
/// Singleton tồn tại xuyên suốt các scene
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game State")]
    public GameState currentState = GameState.Playing;
    
    [Header("Chapter Progress")]
    public int currentChapter = 1; // 1-4: Birth, Baptism, Ministry, Crucifixion
    public string[] chapterNames = {
        "Giáng Sinh tại Bethlehem",
        "Phép rửa tại sông Jordan", 
        "Giảng dạy & Phép lạ",
        "Thập giá & Phục sinh"
    };

    [Header("Player Data")]
    public Vector3 lastCheckpoint;
    public int completedMissions = 0;

    public enum GameState
    {
        MainMenu,
        Playing,
        Paused,
        Cutscene,
        Dialogue,
        Loading
    }

    void Awake()
    {
        // Singleton pattern với DontDestroyOnLoad
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Update()
    {
        // Xử lý phím Escape để pause
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (currentState == GameState.Playing)
            {
                PauseGame();
            }
            else if (currentState == GameState.Paused)
            {
                ResumeGame();
            }
        }
    }

    /// <summary>
    /// Tạm dừng game
    /// </summary>
    public void PauseGame()
    {
        currentState = GameState.Paused;
        Time.timeScale = 0f;
        // Có thể hiện menu pause ở đây
    }

    /// <summary>
    /// Tiếp tục game
    /// </summary>
    public void ResumeGame()
    {
        currentState = GameState.Playing;
        Time.timeScale = 1f;
    }

    /// <summary>
    /// Bắt đầu game mới
    /// </summary>
    public void StartNewGame()
    {
        currentChapter = 1;
        completedMissions = 0;
        currentState = GameState.Playing;
        Time.timeScale = 1f;
        
        // Load chapter đầu tiên
        SceneManager.LoadScene("01_Birth");
    }

    /// <summary>
    /// Chuyển sang chapter tiếp theo
    /// </summary>
    public void NextChapter()
    {
        currentChapter++;
        if (currentChapter > 4)
        {
            // Đã hoàn thành game
            EndGame();
            return;
        }

        string[] sceneNames = { "01_Birth", "02_Baptism", "03_Ministry", "04_Crucifixion_Resurrection" };
        SceneManager.LoadScene(sceneNames[currentChapter - 1]);
    }

    /// <summary>
    /// Lưu checkpoint
    /// </summary>
    public void SaveCheckpoint(Vector3 position)
    {
        lastCheckpoint = position;
        SaveGame();
    }

    /// <summary>
    /// Hoàn thành một mission
    /// </summary>
    public void CompleteMission()
    {
        completedMissions++;
        SaveGame();
    }

    /// <summary>
    /// Lưu game (đơn giản với PlayerPrefs)
    /// </summary>
    public void SaveGame()
    {
        PlayerPrefs.SetInt("CurrentChapter", currentChapter);
        PlayerPrefs.SetInt("CompletedMissions", completedMissions);
        PlayerPrefs.SetFloat("CheckpointX", lastCheckpoint.x);
        PlayerPrefs.SetFloat("CheckpointY", lastCheckpoint.y);
        PlayerPrefs.SetFloat("CheckpointZ", lastCheckpoint.z);
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Load game đã lưu
    /// </summary>
    public void LoadGame()
    {
        if (PlayerPrefs.HasKey("CurrentChapter"))
        {
            currentChapter = PlayerPrefs.GetInt("CurrentChapter");
            completedMissions = PlayerPrefs.GetInt("CompletedMissions");
            lastCheckpoint = new Vector3(
                PlayerPrefs.GetFloat("CheckpointX"),
                PlayerPrefs.GetFloat("CheckpointY"),
                PlayerPrefs.GetFloat("CheckpointZ")
            );

            string[] sceneNames = { "01_Birth", "02_Baptism", "03_Ministry", "04_Crucifixion_Resurrection" };
            if (currentChapter >= 1 && currentChapter <= 4)
            {
                SceneManager.LoadScene(sceneNames[currentChapter - 1]);
            }
        }
    }

    /// <summary>
    /// Kiểm tra có save game không
    /// </summary>
    public bool HasSaveGame()
    {
        return PlayerPrefs.HasKey("CurrentChapter");
    }

    /// <summary>
    /// Xóa save game
    /// </summary>
    public void DeleteSaveGame()
    {
        PlayerPrefs.DeleteAll();
    }

    /// <summary>
    /// Kết thúc game (hoàn thành tất cả chapter)
    /// </summary>
    private void EndGame()
    {
        // Hiển thị màn hình kết thúc hoặc credits
        Debug.Log("Chúc mừng! Bạn đã hoàn thành 'Cuộc Đời Chúa Giê-su'");
        SceneManager.LoadScene("00_MainMenu");
    }

    /// <summary>
    /// Lấy tên chapter hiện tại
    /// </summary>
    public string GetCurrentChapterName()
    {
        if (currentChapter >= 1 && currentChapter <= chapterNames.Length)
        {
            return chapterNames[currentChapter - 1];
        }
        return "Không xác định";
    }
}

