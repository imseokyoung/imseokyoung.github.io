using UnityEngine;

public class ManualRepair : MonoBehaviour
{
    [Header("연결할 것들")]
    public CarOverheatSystem carSystem; // 자동차 과열 시스템 스크립트
    public AudioClip repairSound;       // 수리 소리

    private AudioSource audioSource;
    private bool isPlayerInZone = false; // 플레이어가 구역 안에 있는지

    void Start()
    {
        // 소리 재생용 컴포넌트 추가
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.spatialBlend = 1.0f; // 3D 사운드 (가까이 있어야 들림)
    }

    void Update()
    {
        // 플레이어가 구역 안에 있고 + R키를 눌렀다면
        if (isPlayerInZone && Input.GetKeyDown(KeyCode.R))
        {
            RepairCar();
        }
    }

    void RepairCar()
    {
        Debug.Log("수리 시작!");

        // 1. 소리 재생
        if (repairSound != null)
        {
            audioSource.PlayOneShot(repairSound);
        }

        // 2. 자동차 상태 리셋 (CarOverheatSystem 변수 직접 수정)
        if (carSystem != null)
        {
            carSystem.engineTemperature = 0f;      // 온도 0
            carSystem.engineRunning = true;        // 엔진 켬
            
            // 연기 끄기
            if (carSystem.smokeEffect != null) 
            {
                carSystem.smokeEffect.Stop();
            }
        }
    }

    // 영역에 들어왔는지 감지
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInZone = true;
            Debug.Log("수리 가능 (R키를 누르세요)");
        }
    }

    // 영역에서 나갔는지 감지
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInZone = false;
        }
    }
}