using UnityEngine;

public class CarSteeringWheel : MonoBehaviour
{
    [Header("References")]
    public SmoothCarController_WheelCurve carController; // 차량 컨트롤러 참조

    [Header("Steering Wheel Settings")]
    public float maxSteerAngle = 450f; // 최대 핸들 회전 각도
    public float rotationSpeed = 5f;   // 핸들 회전 속도 보간

    private float targetRotation = 0f;
    private float currentRotation = 0f;

    void Update()
    {
        if (carController == null) return;

        // 차량의 현재 속도와 속도 변화량(speedVelocity) 이용
        // speedVelocity가 양수 → 가속, 음수 → 감속
        float speedFactor = Mathf.Clamp(carController.currentSpeed / carController.maxSpeed, -1f, 1f);

        // 핸들 목표 회전 계산
        targetRotation = carController.currentTurn * maxSteerAngle * Time.deltaTime;

        // 부드럽게 회전
        currentRotation = Mathf.Lerp(currentRotation, targetRotation, Time.deltaTime * rotationSpeed);

        // 핸들 모델 회전 적용 (Z축 기준)
        transform.localRotation = Quaternion.Euler(0f, 0f, -currentRotation);
        // ※ 마이너스 부호는 핸들 방향 맞춤용, 필요에 따라 ± 조정
    }
}
