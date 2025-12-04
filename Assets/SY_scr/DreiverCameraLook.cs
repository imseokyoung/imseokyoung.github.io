using UnityEngine;

public class DriverCameraLook : MonoBehaviour
{
    [Header("마우스 감도")]
    public float mouseSensitivity = 200f; // 마우스 속도

    [Header("고개 회전 제한 (각도)")]
    public float maxLookLeft = -70f;  // 왼쪽으로 얼마나 돌릴지
    public float maxLookRight = 70f;  // 오른쪽으로 얼마나 돌릴지 (히치하이커 보기)
    public float maxLookUp = 20f;     // 위로 올려다보기
    public float maxLookDown = -20f;  // 계기판 내려다보기

    private float xRotation = 0f;
    private float yRotation = 0f;

    void Start()
    {
        // 시작할 때 현재 각도를 기준으로 잡음
        // (만약 각도가 꼬인다면 xRotation, yRotation을 0으로 초기화하세요)
        xRotation = transform.localEulerAngles.x;
        yRotation = transform.localEulerAngles.y;
    }

    void Update()
    {
        // 1. 마우스 입력 받기
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // 2. 회전 값 계산
        yRotation += mouseX; // 좌우 (Y축 회전)
        xRotation -= mouseY; // 상하 (X축 회전)

        // 3. 각도 제한 (목 꺾임 방지)
        xRotation = Mathf.Clamp(xRotation, maxLookDown, maxLookUp);
        yRotation = Mathf.Clamp(yRotation, maxLookLeft, maxLookRight);

        // 4. 카메라에 적용 (자동차를 따라가야 하므로 localRotation 사용)
        transform.localRotation = Quaternion.Euler(xRotation, yRotation, 0f);
    }
}