using UnityEngine;

[RequireComponent(typeof(Light))]
public class RainbowSpotlight : MonoBehaviour
{
    [Tooltip("색이 변하는 속도 (1 = 1초에 전체 무지개 한번 순환)")]
    public float speed = 0.5f;

    [Range(0f, 1f)] public float saturation = 1f;
    [Range(0f, 1f)] public float value = 1f;

    private Light spotLight;

    void Awake()
    {
        spotLight = GetComponent<Light>();
    }

    void Update()
    {
        // hue = 0~1 범위 반복
        float hue = Mathf.Repeat(Time.time * speed, 1f);

        // HSV -> RGB 변환
        Color c = Color.HSVToRGB(hue, saturation, value);

        // 스포트라이트 색상 적용
        spotLight.color = c;
    }
}
