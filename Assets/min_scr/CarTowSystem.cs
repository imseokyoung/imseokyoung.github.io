using UnityEngine;
using UnityEngine.SceneManagement;

public class CarTowSystem : MonoBehaviour
{
    [Header("Idle Detection Settings")]
    public float idleTimeThreshold = 5f;     // 정지 시간 (초)
    public float minMovementSpeed = 0.1f;    // 최소 이동 속도

    [Header("Tow Settings")]
    public GameObject towObject;
    public Vector3 towSpawnOffset = new Vector3(0, 20f, 0);
    public float towSpeed = 5f;
    public float towHeight = 30f;

    [Header("Scene Transition")]
    public bool enableSceneTransition = true;   // 인스펙터에서 씬 전환 여부 체크
    public string nextSceneName = "GameOver";
    public float sceneTransitionDelay = 2f;

    [Header("Visual Effects")]
    public GameObject towBeamEffect;

    private float idleTimer = 0f;
    private bool isTowing = false;
    private GameObject spawnedTowObject;

    private Vector3 originalCarPosition;
    private Vector3 towObjectInitialPosition;

    private Rigidbody carRigidbody;
    private SmoothCarController_WheelCurve carController;

    void Start()
    {
        carRigidbody = GetComponent<Rigidbody>();
        carController = GetComponent<SmoothCarController_WheelCurve>();
        originalCarPosition = transform.position;
    }

    void Update()
    {
        if (isTowing)
        {
            PerformTowing();
            return;
        }

        float currentSpeed = carController != null ? Mathf.Abs(carController.currentSpeed) : 0f;

        if (currentSpeed < minMovementSpeed)
        {
            idleTimer += Time.deltaTime;

            if (idleTimer >= idleTimeThreshold)
                StartTowing();
        }
        else
        {
            idleTimer = 0f;
        }
    }

    void StartTowing()
    {
        isTowing = true;
        idleTimer = 0f;

        Debug.Log("차량이 견인됩니다!");

        if (towObject != null)
        {
            Vector3 spawnPosition = transform.position + towSpawnOffset;
            spawnedTowObject = Instantiate(towObject, spawnPosition, Quaternion.identity);
            towObjectInitialPosition = spawnPosition;
        }

        if (towBeamEffect != null)
        {
            Instantiate(towBeamEffect, transform.position, Quaternion.identity, transform);
        }

        if (carRigidbody != null)
        {
            carRigidbody.useGravity = false;
            carRigidbody.linearVelocity = Vector3.zero;
            carRigidbody.angularVelocity = Vector3.zero;
        }

        if (carController != null)
            carController.enabled = false;
    }

    void PerformTowing()
    {
        Vector3 targetCarPosition = originalCarPosition + Vector3.up * towHeight;

        // 차량 이동
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetCarPosition,
            towSpeed * Time.deltaTime
        );

        // 견인 오브젝트 이동
        if (spawnedTowObject != null)
        {
            Vector3 targetTowPosition = towObjectInitialPosition + Vector3.up * towHeight;

            spawnedTowObject.transform.position = Vector3.MoveTowards(
                spawnedTowObject.transform.position,
                targetTowPosition,
                towSpeed * Time.deltaTime
            );
        }

        // 도착 후 씬 전환 (인스펙터에서 체크)
        if (Vector3.Distance(transform.position, targetCarPosition) < 0.5f)
        {
            if (enableSceneTransition)
                Invoke(nameof(TransitionToNextScene), sceneTransitionDelay);

            enabled = false;
        }
    }

    void TransitionToNextScene()
    {
        Debug.Log($"씬 전환: {nextSceneName}");

        if (string.IsNullOrEmpty(nextSceneName))
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        else
            SceneManager.LoadScene(nextSceneName);
    }

    public void CancelTowing()
    {
        if (!isTowing) return;

        isTowing = false;
        idleTimer = 0f;

        if (spawnedTowObject != null)
            Destroy(spawnedTowObject);

        if (carRigidbody != null)
            carRigidbody.useGravity = true;

        if (carController != null)
            carController.enabled = true;

        Debug.Log("견인이 취소되었습니다.");
    }

    public float GetIdleTime() => idleTimer;
    public bool IsTowing() => isTowing;
}
