using UnityEngine;

public class UFOFloatingAndDash : MonoBehaviour
{
    [Header("Floating Settings")]
    public bool enableFloating = true;      // 부유 기능 켜기/끄기
    public float floatAmplitude = 0.5f;     // 위아래 움직이는 높이
    public float floatSpeed = 2f;           // 위아래 움직임 속도

    [Header("Dash Settings")]
    public float waitTimeBeforeDash = 3f;   // 이 시간 지나면 돌진 시작
    public Vector3 dashTargetPosition;      // 인스펙터에서 직접 입력하는 위치
    public float dashSpeed = 10f;           // 돌진 속도

    [Header("Tilt Settings")]
    public float tiltAngle = 20f;           // 돌진 시 기울어질 각도
    public float tiltSpeed = 5f;            // 기울어지는 속도
    public bool tiltOnZAxis = true;         // Z축으로 기울이기 (false면 X축)

    private Vector3 startPos;
    private float timer = 0f;
    private bool isDashing = false;
    private Quaternion defaultRotation;

    void Start()
    {
        startPos = transform.position;
        defaultRotation = transform.rotation;
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (!isDashing)
        {
            if (enableFloating)
                FloatingMotion();

            if (timer >= waitTimeBeforeDash)
            {
                isDashing = true;
            }
        }
        else
        {
            DashToPosition();
            ApplyTilt();
        }
    }

    /// <summary>
    /// 위아래 부유 운동
    /// </summary>
    private void FloatingMotion()
    {
        float y = Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;
        transform.position = new Vector3(startPos.x, startPos.y + y, startPos.z);

        // 부유 중에는 원래 회전 유지
        transform.rotation = Quaternion.Lerp(transform.rotation, defaultRotation, Time.deltaTime * tiltSpeed);
    }

    /// <summary>
    /// 지정된 Vector3 위치로 돌진
    /// </summary>
    private void DashToPosition()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            dashTargetPosition,
            dashSpeed * Time.deltaTime
        );
    }

    /// <summary>
    /// 돌진 시 UFO 기울이기
    /// </summary>
    private void ApplyTilt()
    {
        Quaternion targetRotation;

        if (tiltOnZAxis)
        {
            // Z축 기준 기울기
            targetRotation = Quaternion.Euler(0, 0, -tiltAngle);
        }
        else
        {
            // X축 기준 기울기
            targetRotation = Quaternion.Euler(tiltAngle, 0, 0);
        }

        transform.rotation = Quaternion.Lerp(
            transform.rotation,
            targetRotation,
            Time.deltaTime * tiltSpeed
        );
    }
}
