using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class RunnerPlayer : MonoBehaviour
{
    [Header("Lanes")]
    public float laneWidth = 2.5f;
    public float laneSwitchSpeed = 14f;

    [Header("Collision")]
    public float hitboxShrink = 0.82f;
    public float overlapPadding = 0.12f;

    private int currentLaneIndex = 1;
    private int targetLaneIndex = 1;
    private float targetX;

    private readonly HashSet<int> hitObstacleIds = new HashSet<int>();

    private void Start()
    {
        targetX = GetLaneX(currentLaneIndex);
        transform.position = new Vector3(targetX, transform.position.y, transform.position.z);

        if (RunnerGameManager.Instance != null)
        {
            RunnerGameManager.Instance.GameStarted += ResetHitTracking;
        }
    }

    private void OnDestroy()
    {
        if (RunnerGameManager.Instance != null)
        {
            RunnerGameManager.Instance.GameStarted -= ResetHitTracking;
        }
    }

    private void ResetHitTracking()
    {
        hitObstacleIds.Clear();
        targetLaneIndex = 1;
        currentLaneIndex = 1;
        targetX = GetLaneX(1);
        transform.position = new Vector3(targetX, transform.position.y, transform.position.z);
    }

    private void Update()
    {
        if (RunnerGameManager.Instance == null || !RunnerGameManager.Instance.IsPlaying || RunnerGameManager.Instance.IsGameOver)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            SetLane(targetLaneIndex - 1);
        }

        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            SetLane(targetLaneIndex + 1);
        }

        float newX = Mathf.MoveTowards(transform.position.x, targetX, laneSwitchSpeed * Time.deltaTime);
        transform.position = new Vector3(newX, transform.position.y, transform.position.z);
    }

    private void LateUpdate()
    {
        if (RunnerGameManager.Instance == null || !RunnerGameManager.Instance.IsPlaying || RunnerGameManager.Instance.IsGameOver)
        {
            return;
        }

        CheckObstacleHits();
    }

    private void SetLane(int laneIndex)
    {
        targetLaneIndex = Mathf.Clamp(laneIndex, 0, 2);
        targetX = GetLaneX(targetLaneIndex);
        currentLaneIndex = targetLaneIndex;
    }

    private float GetLaneX(int laneIndex)
    {
        return (laneIndex - 1) * laneWidth;
    }

    private void CheckObstacleHits()
    {
        BoxCollider box = GetComponent<BoxCollider>();
        Vector3 center = transform.TransformPoint(box.center);
        Vector3 halfExtents = Vector3.Scale(box.size * 0.5f * hitboxShrink, transform.lossyScale);
        halfExtents.x += overlapPadding;
        halfExtents.z += overlapPadding;

        Collider[] hits = Physics.OverlapBox(
            center,
            halfExtents,
            transform.rotation,
            ~0,
            QueryTriggerInteraction.Collide);

        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i].gameObject == gameObject)
            {
                continue;
            }

            RunnerObstacle obstacle = hits[i].GetComponent<RunnerObstacle>();
            if (obstacle == null)
            {
                obstacle = hits[i].GetComponentInParent<RunnerObstacle>();
            }

            if (obstacle == null)
            {
                continue;
            }

            int obstacleId = obstacle.GetInstanceID();
            if (hitObstacleIds.Contains(obstacleId))
            {
                continue;
            }

            if (IsBlockingObstacle(box, obstacle))
            {
                HandleObstacleHit(obstacle);
            }
        }
    }

    private bool IsBlockingObstacle(BoxCollider playerBox, RunnerObstacle obstacle)
    {
        Collider obstacleCollider = obstacle.GetComponent<Collider>();
        if (obstacleCollider == null)
        {
            return true;
        }

        Bounds playerBounds = playerBox.bounds;
        Bounds obstacleBounds = obstacleCollider.bounds;

        Vector3 playerCenter = playerBounds.center;
        Vector3 obstacleCenter = obstacleBounds.center;
        Vector3 playerHalf = playerBounds.extents * hitboxShrink;
        Vector3 obstacleHalf = obstacleBounds.extents * 0.92f;

        bool xOverlap = Mathf.Abs(playerCenter.x - obstacleCenter.x) <= playerHalf.x + obstacleHalf.x + overlapPadding;
        bool zOverlap = Mathf.Abs(playerCenter.z - obstacleCenter.z) <= playerHalf.z + obstacleHalf.z + overlapPadding;
        bool yOverlap = Mathf.Abs(playerCenter.y - obstacleCenter.y) <= playerHalf.y + obstacleHalf.y + overlapPadding;

        return xOverlap && zOverlap && yOverlap;
    }

    private void HandleObstacleHit(RunnerObstacle obstacle)
    {
        if (obstacle == null)
        {
            return;
        }

        hitObstacleIds.Add(obstacle.GetInstanceID());
        Destroy(obstacle.gameObject);
        RunnerGameManager.Instance?.TakeDamage();
    }

    private void OnTriggerEnter(Collider other)
    {
        RunnerObstacle obstacle = other.GetComponent<RunnerObstacle>();
        if (obstacle == null)
        {
            obstacle = other.GetComponentInParent<RunnerObstacle>();
        }

        if (obstacle == null)
        {
            return;
        }

        if (hitObstacleIds.Contains(obstacle.GetInstanceID()))
        {
            return;
        }

        BoxCollider box = GetComponent<BoxCollider>();
        if (!IsBlockingObstacle(box, obstacle))
        {
            return;
        }

        HandleObstacleHit(obstacle);
    }
}
