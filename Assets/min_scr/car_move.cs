using UnityEngine;

public class SmoothCarController_WheelCurve : MonoBehaviour
{
    [Header("Speed Settings")]
    public float maxSpeed = 10f;
    public float maxRotationSpeed = 100f;
    public float accelerationTime = 0.9f;
    public float decelerationTime = 1.5f;

    [Header("사운드 설정")]
    public AudioSource engineAudio; // [추가] 엔진 오디오 소스 연결
    public float minPitch = 1.0f;   // [추가] 정지했을 때 피치
    public float maxPitch = 2.5f;

    [Header("Rotation Friction-like Curve")]
    public AnimationCurve rotationCurve = AnimationCurve.Linear(0, 1, 1, 0.5f);

    public float currentSpeed = 0f;
    private float speedVelocity = 0f;
    public float currentTurn = 0f;
    public float turnVelocity = 0f;

    [Header("Engine Overheat System")]
    public CarOverheatSystem overheat;

    [Header("Fuel System")]
    public CarFuelSystem fuelSystem;

    // 차에 탈 때 소리 켜기 (SimpleCarSystem에서 활성화될 때 실행됨)
    void OnEnable()
    {
        if (engineAudio != null) engineAudio.Play();
    }

    // 차에서 내릴 때 소리 끄기
    void OnDisable()
    {
        if (engineAudio != null) engineAudio.Stop();
    }

    void Update()
    {
        // 1. 엔진 소리 조절 함수 호출 (여기서 호출해야 소리가 바뀜)
        HandleEngineSound();

        bool engineOff = (overheat != null && !overheat.engineRunning);
        bool noFuel = (fuelSystem != null && fuelSystem.IsOutOfFuel());

        // 연료 부족 또는 엔진 꺼짐 시 입력 차단
        float input = (engineOff || noFuel) ? 0f : Input.GetAxis("Vertical");

        if (noFuel)
            Debug.Log("연료가 부족합니다!");

        float effectiveMaxSpeed = maxSpeed;

        // 엔진 과열 시 최고 속도 제한
        if (overheat != null)
            effectiveMaxSpeed *= overheat.heatSpeedMultiplier;

        float targetSpeed = input * effectiveMaxSpeed;

        // 가속/감속 스무딩 적용
        float smoothTime = (Mathf.Abs(targetSpeed) > Mathf.Abs(currentSpeed))
            ? accelerationTime
            : decelerationTime;

        currentSpeed = Mathf.SmoothDamp(currentSpeed, targetSpeed, ref speedVelocity, smoothTime);

        // 속도에 따른 회전(핸들링) 감도 조절
        float speedRatio = Mathf.Clamp01(Mathf.Abs(currentSpeed) / maxSpeed);
        float curveValue = rotationCurve.Evaluate(speedRatio);
        float adjustedRotationSpeed = maxRotationSpeed * curveValue;

        // 엔진 과열이면 회전 속도도 제한
        if (overheat != null)
            adjustedRotationSpeed *= overheat.heatSpeedMultiplier;

        // 좌우 회전 (속도가 조금이라도 있을 때만 회전 가능)
        if (Mathf.Abs(currentSpeed) > 0.1f)
        {
            float horizontalInput = Input.GetAxis("Horizontal");
            float targetTurn = horizontalInput * adjustedRotationSpeed;
            currentTurn = Mathf.SmoothDamp(currentTurn, targetTurn, ref turnVelocity, 0.1f);
            transform.Rotate(Vector3.up * currentTurn * Time.deltaTime);
        }

        // 전진/후진 이동
        transform.Translate(Vector3.forward * currentSpeed * Time.deltaTime);
    }

    // 엔진 소리 조절 함수 (Update 밖으로 뺌)
    void HandleEngineSound()
    {
        if (engineAudio != null)
        {
            // 현재 속도가 최고 속도의 몇 %인지 계산 (0 ~ 1 사이 값)
            float speedRatio = Mathf.Abs(currentSpeed) / maxSpeed;

            // 속도에 따라 피치(음높이)를 조절
            engineAudio.pitch = Mathf.Lerp(minPitch, maxPitch, speedRatio);
        }
    }
}