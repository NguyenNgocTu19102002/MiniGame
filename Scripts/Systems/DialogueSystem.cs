using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// Hệ thống hội thoại - Quản lý việc hiển thị các đoạn hội thoại trong game
/// Sử dụng Singleton pattern để có thể truy cập từ bất kỳ đâu
/// </summary>
public class DialogueSystem : MonoBehaviour
{
    [Header("UI References")]
    public GameObject panel;
    public TMP_Text dialogueText;
    public TMP_Text speakerNameText; // Tên người nói (tùy chọn)
    public Button nextButton;

    [Header("Settings")]
    public float typingSpeed = 0.05f; // Tốc độ hiện chữ từng ký tự
    public bool useTypingEffect = true;

    private Queue<string> sentences = new Queue<string>();
    private bool isTyping = false;
    private string currentSentence;

    public static DialogueSystem Instance;

    // Event khi hội thoại kết thúc
    public System.Action OnDialogueEnd;

    void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        if (panel != null)
            panel.SetActive(false);

        if (nextButton != null)
            nextButton.onClick.AddListener(OnNextButtonClicked);
    }

    void Update()
    {
        // Nhấn Space hoặc Enter để tiếp tục hội thoại
        if (panel != null && panel.activeSelf && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)))
        {
            OnNextButtonClicked();
        }
    }

    /// <summary>
    /// Bắt đầu hội thoại với danh sách các câu
    /// </summary>
    public void StartDialogue(string[] lines, string speakerName = "")
    {
        if (panel == null) return;

        panel.SetActive(true);
        sentences.Clear();

        if (speakerNameText != null)
            speakerNameText.text = speakerName;

        foreach (string s in lines)
            sentences.Enqueue(s);

        DisplayNextSentence();
    }

    /// <summary>
    /// Hiển thị câu tiếp theo trong hàng đợi
    /// </summary>
    public void DisplayNextSentence()
    {
        // Nếu đang gõ chữ, hiện hết câu ngay
        if (isTyping)
        {
            StopAllCoroutines();
            dialogueText.text = currentSentence;
            isTyping = false;
            return;
        }

        if (sentences.Count == 0)
        {
            EndDialogue();
            return;
        }

        currentSentence = sentences.Dequeue();

        if (useTypingEffect)
        {
            StartCoroutine(TypeSentence(currentSentence));
        }
        else
        {
            dialogueText.text = currentSentence;
        }
    }

    /// <summary>
    /// Hiệu ứng gõ chữ từng ký tự
    /// </summary>
    private System.Collections.IEnumerator TypeSentence(string sentence)
    {
        isTyping = true;
        dialogueText.text = "";

        foreach (char letter in sentence.ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
    }

    /// <summary>
    /// Kết thúc hội thoại
    /// </summary>
    private void EndDialogue()
    {
        panel.SetActive(false);
        OnDialogueEnd?.Invoke();
    }

    /// <summary>
    /// Xử lý khi nhấn nút Next
    /// </summary>
    private void OnNextButtonClicked()
    {
        DisplayNextSentence();
    }

    /// <summary>
    /// Kiểm tra xem đang có hội thoại hay không
    /// </summary>
    public bool IsDialogueActive()
    {
        return panel != null && panel.activeSelf;
    }
}

