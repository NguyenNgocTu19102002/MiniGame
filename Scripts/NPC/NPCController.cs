using UnityEngine;

/// <summary>
/// Điều khiển NPC - Có thể đứng yên hoặc đi tuần tra theo các điểm
/// Sử dụng cho các nhân vật phụ như dân làng, môn đệ, v.v.
/// </summary>
public class NPCController : MonoBehaviour
{
    [Header("Patrol Settings")]
    public Transform[] patrolPoints; // Các điểm tuần tra
    public float moveSpeed = 2f;
    public float waitTime = 2f; // Thời gian dừng tại mỗi điểm
    public bool randomPatrol = false; // Đi ngẫu nhiên thay vì theo thứ tự

    [Header("Animation")]
    public Animator animator;
    public string walkAnimParam = "IsWalking";
    public string idleAnimParam = "IsIdle";

    [Header("Behavior")]
    public bool facePlayer = true; // Quay mặt về phía player khi gần
    public float facePlayerDistance = 5f;
    public bool stopWhenTalking = true; // Dừng lại khi đang nói chuyện

    private int currentPointIndex = 0;
    private float waitTimer = 0f;
    private bool isWaiting = false;
    private bool isTalking = false;
    private Transform playerTransform;

    void Start()
    {
        // Tìm player
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            playerTransform = player.transform;

        // Nếu có animator, set idle ban đầu
        if (animator != null)
        {
            animator.SetBool(idleAnimParam, true);
            animator.SetBool(walkAnimParam, false);
        }
    }

    void Update()
    {
        // Nếu đang nói chuyện, dừng lại
        if (isTalking && stopWhenTalking)
        {
            SetWalkAnimation(false);
            return;
        }

        // Quay mặt về phía player nếu gần
        if (facePlayer && playerTransform != null)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);
            if (distanceToPlayer <= facePlayerDistance)
            {
                FaceTarget(playerTransform.position);
                return; // Dừng di chuyển khi quay về player
            }
        }

        // Di chuyển tuần tra
        Patrol();
    }

    /// <summary>
    /// Logic di chuyển tuần tra
    /// </summary>
    private void Patrol()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;

        if (isWaiting)
        {
            // Đang chờ tại điểm
            waitTimer += Time.deltaTime;
            SetWalkAnimation(false);

            if (waitTimer >= waitTime)
            {
                isWaiting = false;
                waitTimer = 0f;
                MoveToNextPoint();
            }
        }
        else
        {
            // Di chuyển đến điểm tiếp theo
            Transform targetPoint = patrolPoints[currentPointIndex];
            Vector3 direction = (targetPoint.position - transform.position).normalized;
            direction.y = 0; // Giữ NPC trên mặt đất

            // Di chuyển
            transform.position = Vector3.MoveTowards(
                transform.position, 
                targetPoint.position, 
                moveSpeed * Time.deltaTime
            );

            // Quay mặt theo hướng di chuyển
            if (direction.magnitude > 0.1f)
            {
                FaceTarget(targetPoint.position);
            }

            SetWalkAnimation(true);

            // Kiểm tra đã đến điểm chưa
            if (Vector3.Distance(transform.position, targetPoint.position) < 0.1f)
            {
                isWaiting = true;
            }
        }
    }

    /// <summary>
    /// Chuyển sang điểm tiếp theo
    /// </summary>
    private void MoveToNextPoint()
    {
        if (randomPatrol)
        {
            currentPointIndex = Random.Range(0, patrolPoints.Length);
        }
        else
        {
            currentPointIndex = (currentPointIndex + 1) % patrolPoints.Length;
        }
    }

    /// <summary>
    /// Quay mặt về phía mục tiêu
    /// </summary>
    private void FaceTarget(Vector3 targetPosition)
    {
        Vector3 direction = (targetPosition - transform.position).normalized;
        direction.y = 0;

        if (direction.magnitude > 0.1f)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);
        }
    }

    /// <summary>
    /// Set animation đi bộ
    /// </summary>
    private void SetWalkAnimation(bool isWalking)
    {
        if (animator == null) return;

        animator.SetBool(walkAnimParam, isWalking);
        animator.SetBool(idleAnimParam, !isWalking);
    }

    /// <summary>
    /// Gọi khi bắt đầu nói chuyện
    /// </summary>
    public void StartTalking()
    {
        isTalking = true;
        SetWalkAnimation(false);
    }

    /// <summary>
    /// Gọi khi kết thúc nói chuyện
    /// </summary>
    public void StopTalking()
    {
        isTalking = false;
    }

    /// <summary>
    /// Dừng tuần tra
    /// </summary>
    public void StopPatrol()
    {
        enabled = false;
        SetWalkAnimation(false);
    }

    /// <summary>
    /// Tiếp tục tuần tra
    /// </summary>
    public void ResumePatrol()
    {
        enabled = true;
    }

    // Vẽ đường tuần tra trong Editor
    void OnDrawGizmosSelected()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;

        Gizmos.color = Color.yellow;
        for (int i = 0; i < patrolPoints.Length; i++)
        {
            if (patrolPoints[i] == null) continue;

            Gizmos.DrawWireSphere(patrolPoints[i].position, 0.3f);

            int nextIndex = (i + 1) % patrolPoints.Length;
            if (patrolPoints[nextIndex] != null)
            {
                Gizmos.DrawLine(patrolPoints[i].position, patrolPoints[nextIndex].position);
            }
        }
    }
}

