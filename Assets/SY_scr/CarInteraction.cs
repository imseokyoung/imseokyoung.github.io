using UnityEngine;

public class CarInteraction : MonoBehaviour
{
    public GameObject player; // 인스펙터에서 플레이어(npc_cai_00...) 할당
    public CarCameraController carCamera; // 인스펙터에서 자동차 카메라 스크립트 할당
    public SmoothCarController_WheelCurve carController; // 자동차 움직임 스크립트 할당
    public CarFuelSystem carFuelSystem; // 자동차 연료 시스템 할당 (옵션)
    public GameObject playerCamera; // 플레이어의 1인칭 카메라 오브젝트 할당
    public Transform driverSeat; // 운전석 위치 (자동차 내부에 빈 GameObject 만들고 할당)

    private bool canEnterCar = false;
    private bool inCar = false;

    void Start()
    {
        // 게임 시작 시 자동차 컨트롤과 카메라 비활성화
        if (carController != null) carController.enabled = false;
        if (carFuelSystem != null) carFuelSystem.enabled = false;
        if (carCamera != null) carCamera.enabled = false;
    }

    void OnTriggerEnter(Collider other)
    {
    // 게임을 실행하고 문쪽으로 걸어갔을 때 콘솔에 이 메시지가 떠야 정상입니다.
    Debug.Log("Entered Interaction Zone: " + other.gameObject.name); 

    if (other.gameObject == player)
    {
        canEnterCar = true;
        Debug.Log("Player Detected. Press F.");
        // ... (나머지 코드)
    }
}
    

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject == player)
        {
            canEnterCar = false;
            Debug.Log("Exited car interaction zone.");
            // UI 텍스트 숨기기 기능 추가 가능
        }
    }

    void Update()
    {
        if (canEnterCar && Input.GetKeyDown(KeyCode.F) && !inCar)
        {
            EnterCar();
        }
        else if (inCar && Input.GetKeyDown(KeyCode.F)) // F키로 하차 (혹은 다른 키)
        {
            ExitCar();
        }
    }

    
    void EnterCar()
    {
        inCar = true;

        // 1. 플레이어 컨트롤 및 렌더러 비활성화 (보이지 않게)
        player.SetActive(false); // 또는 Rigidbody, Collider, PlayerController 스크립트 비활성화
        // player.GetComponent<PlayerController>().enabled = false; // 예시
        // player.GetComponent<Renderer>().enabled = false; // 만약 Mesh Renderer가 있다면

        // 2. 플레이어 카메라 비활성화
        if (playerCamera != null)
        {
            playerCamera.SetActive(false); // 카메라 오브젝트 자체를 비활성화
        }

        // 3. 자동차 컨트롤 및 카메라 활성화
        if (carController != null) carController.enabled = true;
        if (carFuelSystem != null) carFuelSystem.enabled = true;
        if (carCamera != null) carCamera.enabled = true;

        // [선택 사항] 플레이어를 운전석으로 이동시킴 (나중에 하차 시 원래 위치로)
        if (driverSeat != null)
        {
             // 플레이어 오브젝트를 운전석 위치로 순간이동 (이동하는 동안 안 보이므로 괜찮음)
             player.transform.position = driverSeat.position;
             player.transform.rotation = driverSeat.rotation;
        }

        Debug.Log("Entered car.");
    }

    void ExitCar()
    {
        inCar = false;

        // 1. 플레이어 컨트롤 및 렌더러 활성화
        player.SetActive(true);
        // player.GetComponent<PlayerController>().enabled = true; // 예시
        // player.GetComponent<Renderer>().enabled = true; // 만약 Mesh Renderer가 있다면

        // 2. 플레이어 카메라 활성화
        if (playerCamera != null)
        {
            playerCamera.SetActive(true);
        }

        // 3. 자동차 컨트롤 및 카메라 비활성화
        if (carController != null) carController.enabled = false;
        if (carFuelSystem != null) carFuelSystem.enabled = false;
        if (carCamera != null) carCamera.enabled = false;

        // [선택 사항] 플레이어를 자동차 밖으로 이동
        // (예: 자동차의 약간 뒤 또는 옆으로)
        player.transform.position = transform.position + transform.right * 2f; // 자동차 오른쪽으로 2m

        Debug.Log("Exited car.");
    }
}