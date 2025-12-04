using UnityEngine;

public class SimpleCarSystem : MonoBehaviour
{
    [Header("1. 필수 할당 항목")]
    public GameObject playerObject;
    public GameObject playerCamera;
    public GameObject carCamera;
    public MonoBehaviour carController;
    public GameObject driverModel;

    [Header("2. 하차 위치 설정")]
    public Transform exitPoint;

    [Header("3. 엔진 과열 시스템")]
    public CarOverheatSystem overheatSystem; // CarOverheatSystem 참조

    [Header("4. 엔진 냉각 설정")]
    public float coolDownHoldTime = 3.0f; // R키를 눌러야 하는 시간
    private float currentHoldTime = 0f;

    [Header("5. 상태 (건드리지 마세요)")]
    public bool isPlayerNearby = false;
    public bool isDriving = false;

    [Header("사운드 SFX")]
    public AudioSource sfxAudio;     // [추가] 효과음용 오디오 소스
    public AudioClip doorOpenSound;  // [추가] 문 여는 소리 파일
    public AudioClip doorCloseSound;

    void Start()
    {
        if (playerObject != null) playerObject.SetActive(true);
        if (playerCamera != null) playerCamera.SetActive(true);
        if (carCamera != null) carCamera.SetActive(false);
        if (carController != null) carController.enabled = false;
        if (driverModel != null) driverModel.SetActive(false);
    }

    void Update()
    {
        // R키를 3초간 누르고 있으면 엔진 냉각
        if (isPlayerNearby && !isDriving)
        {
            if (Input.GetKey(KeyCode.R))
            {
                currentHoldTime += Time.deltaTime;

                // 진행 상황 표시 (선택사항)
                if (currentHoldTime < coolDownHoldTime)
                {
                    Debug.Log($"엔진 냉각 중... {currentHoldTime:F1}/{coolDownHoldTime}초");
                }

                // 3초가 되면 냉각 실행
                if (currentHoldTime >= coolDownHoldTime)
                {
                    if (overheatSystem != null)
                    {
                        overheatSystem.CoolEngine();
                        Debug.Log("엔진 냉각 완료!");
                    }
                    currentHoldTime = 0f; // 초기화
                }
            }
            else
            {
                // R키를 떼면 타이머 리셋
                if (currentHoldTime > 0f)
                {
                    Debug.Log("엔진 냉각 취소됨");
                    currentHoldTime = 0f;
                }
            }
        }
        else
        {
            // 플레이어가 범위를 벗어나거나 운전 중이면 타이머 리셋
            currentHoldTime = 0f;
        }

        // F키를 눌렀을 때 로직
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (isDriving)
            {
                ExitCar();
            }
            else if (isPlayerNearby)
            {
                EnterCar();
            }
        }
    }

    void EnterCar()
    {
        isDriving = true;
        playerObject.SetActive(false);
        carCamera.SetActive(true);
        if (carController != null) carController.enabled = true;
        if (driverModel != null) driverModel.SetActive(true);
        if (sfxAudio != null && doorOpenSound != null)
        {
            sfxAudio.PlayOneShot(doorOpenSound);
        }
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        Debug.Log("탑승 완료! 운전석 시점입니다.");
    }

    void ExitCar()
    {   
        if (sfxAudio != null && doorCloseSound != null)
        {
            sfxAudio.PlayOneShot(doorCloseSound);
        }
        isDriving = false;
        if (carController != null) carController.enabled = false;
        carCamera.SetActive(false);
        if (driverModel != null) driverModel.SetActive(false);

        if (exitPoint != null)
        {
            playerObject.transform.position = exitPoint.position;
            playerObject.transform.rotation = exitPoint.rotation;
        }
        else
        {
            playerObject.transform.position = transform.position + (-transform.right * 2f);
        }

        playerObject.SetActive(true);
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        Debug.Log("하차 완료! 플레이어 시점입니다.");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = true;
            Debug.Log("탑승 가능 (F키를 누르세요)");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = false;
        }
    }
}