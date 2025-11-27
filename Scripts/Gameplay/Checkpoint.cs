using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Checkpoint - Lưu vị trí hồi sinh của người chơi
/// </summary>
public class Checkpoint : MonoBehaviour
{
    [Header("Checkpoint Settings")]
    public string checkpointId;
    public bool isActive = false;
    public bool activateOnce = true;

    [Header("Visual")]
    public GameObject activeVisual;   // Hiệu ứng khi đã kích hoạt
    public GameObject inactiveVisual; // Hiệu ứng khi chưa kích hoạt
    public ParticleSystem activateEffect;

    [Header("Audio")]
    public AudioClip activateSound;

    [Header("Events")]
    public UnityEvent OnCheckpointActivated;

    private static Checkpoint currentActiveCheckpoint;

    void Start()
    {
        UpdateVisual();
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (activateOnce && isActive) return;

        ActivateCheckpoint();
    }

    /// <summary>
    /// Kích hoạt checkpoint
    /// </summary>
    public void ActivateCheckpoint()
    {
        // Hủy kích hoạt checkpoint cũ
        if (currentActiveCheckpoint != null && currentActiveCheckpoint != this)
        {
            currentActiveCheckpoint.Deactivate();
        }

        isActive = true;
        currentActiveCheckpoint = this;

        // Lưu vị trí vào GameManager
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SaveCheckpoint(transform.position);
        }

        // Hiệu ứng
        UpdateVisual();

        if (activateEffect != null)
            activateEffect.Play();

        if (activateSound != null && AudioManager.Instance != null)
            AudioManager.Instance.PlaySFX(activateSound);

        OnCheckpointActivated?.Invoke();

        Debug.Log($"Checkpoint activated: {checkpointId}");
    }

    /// <summary>
    /// Hủy kích hoạt checkpoint
    /// </summary>
    public void Deactivate()
    {
        isActive = false;
        UpdateVisual();
    }

    /// <summary>
    /// Cập nhật hiệu ứng visual
    /// </summary>
    private void UpdateVisual()
    {
        if (activeVisual != null)
            activeVisual.SetActive(isActive);
        
        if (inactiveVisual != null)
            inactiveVisual.SetActive(!isActive);
    }

    /// <summary>
    /// Lấy checkpoint đang hoạt động
    /// </summary>
    public static Checkpoint GetCurrentCheckpoint()
    {
        return currentActiveCheckpoint;
    }

    /// <summary>
    /// Respawn player tại checkpoint
    /// </summary>
    public static void RespawnPlayer()
    {
        if (currentActiveCheckpoint == null)
        {
            Debug.LogWarning("Không có checkpoint nào được kích hoạt!");
            return;
        }

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            CharacterController cc = player.GetComponent<CharacterController>();
            if (cc != null)
            {
                cc.enabled = false;
                player.transform.position = currentActiveCheckpoint.transform.position;
                cc.enabled = true;
            }
            else
            {
                player.transform.position = currentActiveCheckpoint.transform.position;
            }
        }
    }

    // Vẽ gizmo trong Editor
    void OnDrawGizmos()
    {
        Gizmos.color = isActive ? Color.green : Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 1f);
        Gizmos.DrawIcon(transform.position + Vector3.up * 2f, "d_Favorite Icon", true);
    }
}

