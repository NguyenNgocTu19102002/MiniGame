using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Events;

/// <summary>
/// Kích hoạt phân đoạn cắt cảnh (Cutscene) khi Player đi vào vùng trigger
/// Sử dụng Unity Timeline/Playable Director
/// </summary>
public class CutsceneTrigger : MonoBehaviour
{
    [Header("Cutscene Settings")]
    public PlayableDirector cutscene;
    public bool playOnce = true; // Chỉ phát một lần
    public bool disablePlayerControl = true; // Tắt điều khiển player khi cutscene

    [Header("Camera Settings")]
    public Camera cutsceneCamera; // Camera riêng cho cutscene (tùy chọn)
    
    [Header("Events")]
    public UnityEvent OnCutsceneStart;
    public UnityEvent OnCutsceneEnd;

    private bool hasPlayed = false;
    private PlayerMovement playerMovement;
    private Camera mainCamera;

    void Start()
    {
        if (cutscene != null)
        {
            cutscene.stopped += OnCutsceneStopped;
        }

        if (cutsceneCamera != null)
        {
            cutsceneCamera.gameObject.SetActive(false);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (playOnce && hasPlayed) return;
        if (cutscene == null) return;

        hasPlayed = true;
        playerMovement = other.GetComponent<PlayerMovement>();

        StartCutscene();
    }

    /// <summary>
    /// Bắt đầu phát cutscene
    /// </summary>
    private void StartCutscene()
    {
        // Tắt điều khiển player
        if (disablePlayerControl && playerMovement != null)
        {
            playerMovement.enabled = false;
        }

        // Chuyển camera nếu có
        if (cutsceneCamera != null)
        {
            mainCamera = Camera.main;
            if (mainCamera != null)
                mainCamera.gameObject.SetActive(false);
            cutsceneCamera.gameObject.SetActive(true);
        }

        // Phát cutscene
        cutscene.Play();
        OnCutsceneStart?.Invoke();
    }

    /// <summary>
    /// Xử lý khi cutscene kết thúc
    /// </summary>
    private void OnCutsceneStopped(PlayableDirector director)
    {
        // Bật lại điều khiển player
        if (disablePlayerControl && playerMovement != null)
        {
            playerMovement.enabled = true;
        }

        // Chuyển lại camera chính
        if (cutsceneCamera != null && mainCamera != null)
        {
            cutsceneCamera.gameObject.SetActive(false);
            mainCamera.gameObject.SetActive(true);
        }

        OnCutsceneEnd?.Invoke();
    }

    /// <summary>
    /// Cho phép phát lại cutscene (reset trạng thái)
    /// </summary>
    public void ResetTrigger()
    {
        hasPlayed = false;
    }

    /// <summary>
    /// Bỏ qua cutscene đang phát
    /// </summary>
    public void SkipCutscene()
    {
        if (cutscene != null && cutscene.state == PlayState.Playing)
        {
            cutscene.time = cutscene.duration;
            cutscene.Evaluate();
            cutscene.Stop();
        }
    }

    void OnDestroy()
    {
        if (cutscene != null)
        {
            cutscene.stopped -= OnCutsceneStopped;
        }
    }
}

