using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Trigger cho các mission nhỏ trong game
/// Ví dụ: Chữa bệnh, Giảng trên núi, Gọi môn đệ
/// </summary>
public class MissionTrigger : MonoBehaviour
{
    [Header("Mission Info")]
    public string missionId;
    public string missionName;
    [TextArea(2, 5)]
    public string missionDescription;

    [Header("Trigger Settings")]
    public bool autoStart = false; // Tự động bắt đầu khi đến gần
    public bool oneTimeOnly = true; // Chỉ hoàn thành một lần
    public KeyCode startKey = KeyCode.E;

    [Header("Objectives")]
    public MissionObjective[] objectives;
    
    [Header("Dialogue")]
    public string[] startDialogue;
    public string[] completeDialogue;
    public string npcSpeaker = "";

    [Header("Events")]
    public UnityEvent OnMissionStart;
    public UnityEvent OnMissionComplete;
    public UnityEvent OnMissionFailed;

    [Header("UI")]
    public GameObject missionPrompt; // UI hiện "Nhấn E để bắt đầu mission"
    public GameObject objectiveUI; // UI hiện các mục tiêu

    private bool isActive = false;
    private bool isCompleted = false;
    private bool playerInRange = false;
    private int completedObjectives = 0;

    [System.Serializable]
    public class MissionObjective
    {
        public string description;
        public bool isCompleted;
        public ObjectiveType type;
        public int requiredCount;
        public int currentCount;
    }

    public enum ObjectiveType
    {
        ReachLocation,
        TalkToNPC,
        CollectItem,
        HealPerson,
        Custom
    }

    void Start()
    {
        if (missionPrompt != null)
            missionPrompt.SetActive(false);
    }

    void Update()
    {
        if (playerInRange && !isActive && !isCompleted)
        {
            if (autoStart)
            {
                StartMission();
            }
            else if (Input.GetKeyDown(startKey))
            {
                StartMission();
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (oneTimeOnly && isCompleted) return;

        playerInRange = true;

        if (!autoStart && missionPrompt != null)
            missionPrompt.SetActive(true);
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerInRange = false;

        if (missionPrompt != null)
            missionPrompt.SetActive(false);
    }

    /// <summary>
    /// Bắt đầu mission
    /// </summary>
    public void StartMission()
    {
        if (isActive || (oneTimeOnly && isCompleted)) return;

        isActive = true;
        completedObjectives = 0;

        // Ẩn prompt
        if (missionPrompt != null)
            missionPrompt.SetActive(false);

        // Hiện dialogue bắt đầu
        if (startDialogue != null && startDialogue.Length > 0)
        {
            if (DialogueSystem.Instance != null)
            {
                DialogueSystem.Instance.OnDialogueEnd = OnStartDialogueEnd;
                DialogueSystem.Instance.StartDialogue(startDialogue, npcSpeaker);
            }
        }
        else
        {
            OnStartDialogueEnd();
        }

        Debug.Log($"Mission Started: {missionName}");
    }

    /// <summary>
    /// Xử lý khi dialogue bắt đầu kết thúc
    /// </summary>
    private void OnStartDialogueEnd()
    {
        OnMissionStart?.Invoke();

        // Hiện objective UI
        if (objectiveUI != null)
            objectiveUI.SetActive(true);
    }

    /// <summary>
    /// Hoàn thành một objective
    /// </summary>
    public void CompleteObjective(int index)
    {
        if (index < 0 || index >= objectives.Length) return;
        if (objectives[index].isCompleted) return;

        objectives[index].isCompleted = true;
        completedObjectives++;

        // Kiểm tra hoàn thành tất cả
        if (completedObjectives >= objectives.Length)
        {
            CompleteMission();
        }
    }

    /// <summary>
    /// Cập nhật tiến độ objective
    /// </summary>
    public void UpdateObjectiveProgress(int index, int amount = 1)
    {
        if (index < 0 || index >= objectives.Length) return;
        if (objectives[index].isCompleted) return;

        objectives[index].currentCount += amount;

        if (objectives[index].currentCount >= objectives[index].requiredCount)
        {
            CompleteObjective(index);
        }
    }

    /// <summary>
    /// Hoàn thành mission
    /// </summary>
    public void CompleteMission()
    {
        isActive = false;
        isCompleted = true;

        // Ẩn objective UI
        if (objectiveUI != null)
            objectiveUI.SetActive(false);

        // Hiện dialogue hoàn thành
        if (completeDialogue != null && completeDialogue.Length > 0)
        {
            if (DialogueSystem.Instance != null)
            {
                DialogueSystem.Instance.OnDialogueEnd = OnCompleteDialogueEnd;
                DialogueSystem.Instance.StartDialogue(completeDialogue, npcSpeaker);
            }
        }
        else
        {
            OnCompleteDialogueEnd();
        }

        Debug.Log($"Mission Completed: {missionName}");
    }

    /// <summary>
    /// Xử lý khi dialogue hoàn thành kết thúc
    /// </summary>
    private void OnCompleteDialogueEnd()
    {
        OnMissionComplete?.Invoke();

        // Thông báo GameManager
        if (GameManager.Instance != null)
            GameManager.Instance.CompleteMission();
    }

    /// <summary>
    /// Thất bại mission
    /// </summary>
    public void FailMission()
    {
        isActive = false;
        OnMissionFailed?.Invoke();

        if (objectiveUI != null)
            objectiveUI.SetActive(false);

        Debug.Log($"Mission Failed: {missionName}");
    }

    /// <summary>
    /// Reset mission
    /// </summary>
    public void ResetMission()
    {
        isActive = false;
        isCompleted = false;
        completedObjectives = 0;

        foreach (var obj in objectives)
        {
            obj.isCompleted = false;
            obj.currentCount = 0;
        }
    }

    /// <summary>
    /// Kiểm tra mission đang hoạt động
    /// </summary>
    public bool IsActive() => isActive;

    /// <summary>
    /// Kiểm tra mission đã hoàn thành
    /// </summary>
    public bool IsCompleted() => isCompleted;
}

