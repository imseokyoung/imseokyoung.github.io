using UnityEngine;

public class CarCameraController : MonoBehaviour
{
    public enum CameraMode { FirstPerson, ThirdPerson }

    [Header("Camera Settings")]
    public CameraMode mode = CameraMode.ThirdPerson; 
    public Transform car;                            
    public Vector3 firstPersonOffset = new Vector3(0, 1.2f, 0.5f);  
    public Vector3 thirdPersonOffset = new Vector3(0, 5f, -10f);     
    public float lookSpeed = 2f;
    public float followSpeed = 5f;  

    private float yaw = 0f;
    private float pitch = 0f;

    void Start()
    {
        // 스크립트가 켜질 때(차에 탈 때) 시선 정면 초기화
        yaw = 0f;
        pitch = 0f;
    }

    void OnEnable()
    {
        // 차에 탈 때마다 시선이 차의 정면을 보도록 리셋
        yaw = 0f;
        pitch = 0f;
    }

    void LateUpdate()
    {
        if (car == null) return;

        switch (mode)
        {
            case CameraMode.FirstPerson:
                FirstPersonUpdate();
                break;

            case CameraMode.ThirdPerson:
                ThirdPersonUpdate();
                break;
        }
    }

    void FirstPersonUpdate()
    {
        // 위치 = 차의 위치 + 오프셋
        transform.position = car.TransformPoint(firstPersonOffset);

        // 마우스 입력 (고개 돌리기)
        yaw += Input.GetAxis("Mouse X") * lookSpeed;
        pitch -= Input.GetAxis("Mouse Y") * lookSpeed;
        pitch = Mathf.Clamp(pitch, -45f, 45f); // 위아래 각도 제한 조금 늘림

        // [중요 수정] 회전 = "차의 회전" + "마우스 회전"
        // 이렇게 해야 차가 우회전하면 시야도 같이 우회전합니다.
        transform.rotation = car.rotation * Quaternion.Euler(pitch, yaw, 0f);
    }

    void ThirdPersonUpdate()
    {
        Vector3 desiredPosition = car.TransformPoint(thirdPersonOffset);
        transform.position = Vector3.Lerp(transform.position, desiredPosition, followSpeed * Time.deltaTime);

        Quaternion desiredRotation = Quaternion.LookRotation(car.position - transform.position, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, followSpeed * Time.deltaTime);
    }
}