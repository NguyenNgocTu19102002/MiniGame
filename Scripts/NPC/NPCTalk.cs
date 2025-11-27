using UnityEngine;

/// <summary>
/// Component cho phép NPC có thể nói chuyện với Player
/// Kết hợp với DialogueSystem để hiển thị hội thoại
/// </summary>
public class NPCTalk : MonoBehaviour
{
    [Header("NPC Info")]
    public string npcName = "Người dân";
    
    [Header("Dialogue")]
    [TextArea(3, 10)]
    public string[] dialogueLines; // Các dòng hội thoại
    
    [Header("Interaction Settings")]
    public float interactionRadius = 3f; // Bán kính tương tác
    public KeyCode interactKey = KeyCode.E;
    public bool canInteractMultipleTimes = true; // Cho phép nói chuyện nhiều lần
    
    [Header("UI")]
    public GameObject interactionPrompt; // UI hiện "Nhấn E để nói chuyện"
    
    [Header("Optional Components")]
    public NPCController npcController; // Để dừng NPC khi nói chuyện

    private bool playerInRange = false;
    private bool hasInteracted = false;
    private Transform playerTransform;

    void Start()
    {
        // Ẩn prompt ban đầu
        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        // Tự động tìm NPCController nếu chưa assign
        if (npcController == null)
            npcController = GetComponent<NPCController>();
    }

    void Update()
    {
        // Kiểm tra player trong phạm vi
        CheckPlayerDistance();

        // Xử lý input tương tác
        if (playerInRange && Input.GetKeyDown(interactKey))
        {
            // Kiểm tra điều kiện tương tác
            if (!canInteractMultipleTimes && hasInteracted) return;
            if (DialogueSystem.Instance != null && DialogueSystem.Instance.IsDialogueActive()) return;

            StartDialogue();
        }
    }

    /// <summary>
    /// Kiểm tra khoảng cách với Player
    /// </summary>
    private void CheckPlayerDistance()
    {
        if (playerTransform == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
                playerTransform = player.transform;
            return;
        }

        float distance = Vector3.Distance(transform.position, playerTransform.position);
        bool wasInRange = playerInRange;
        playerInRange = distance <= interactionRadius;

        // Cập nhật UI prompt
        if (playerInRange != wasInRange)
        {
            if (interactionPrompt != null)
            {
                bool showPrompt = playerInRange && (canInteractMultipleTimes || !hasInteracted);
                interactionPrompt.SetActive(showPrompt);
            }
        }
    }

    /// <summary>
    /// Bắt đầu hội thoại
    /// </summary>
    private void StartDialogue()
    {
        if (dialogueLines == null || dialogueLines.Length == 0)
        {
            Debug.LogWarning($"NPC {npcName} không có dialogue!");
            return;
        }

        hasInteracted = true;

        // Ẩn prompt
        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        // Dừng NPC di chuyển
        if (npcController != null)
            npcController.StartTalking();

        // Quay NPC về phía player
        FacePlayer();

        // Bắt đầu dialogue
        if (DialogueSystem.Instance != null)
        {
            DialogueSystem.Instance.OnDialogueEnd = OnDialogueFinished;
            DialogueSystem.Instance.StartDialogue(dialogueLines, npcName);
        }
    }

    /// <summary>
    /// Quay mặt về phía player
    /// </summary>
    private void FacePlayer()
    {
        if (playerTransform == null) return;

        Vector3 direction = (playerTransform.position - transform.position).normalized;
        direction.y = 0;

        if (direction.magnitude > 0.1f)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    /// <summary>
    /// Xử lý khi hội thoại kết thúc
    /// </summary>
    private void OnDialogueFinished()
    {
        // Cho phép NPC tiếp tục di chuyển
        if (npcController != null)
            npcController.StopTalking();

        // Hiện lại prompt nếu cho phép tương tác nhiều lần
        if (canInteractMultipleTimes && playerInRange && interactionPrompt != null)
            interactionPrompt.SetActive(true);
    }

    /// <summary>
    /// Thay đổi nội dung hội thoại (dùng cho quest system)
    /// </summary>
    public void SetDialogue(string[] newLines)
    {
        dialogueLines = newLines;
    }

    /// <summary>
    /// Reset trạng thái tương tác
    /// </summary>
    public void ResetInteraction()
    {
        hasInteracted = false;
    }

    // Vẽ vùng tương tác trong Editor
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, interactionRadius);
    }
}

