using UnityEngine;
using UnityEngine.UI;

public class ArrestEffect : MonoBehaviour
{
    public Image backgroundPanel; // ArrestPanel 본체 (검정 배경)
    public float flashSpeed = 0.5f; // 깜빡이는 속도

    void Update()
    {
        // 시간(Time.time)에 따라 색상을 왔다 갔다 하게 만듦 (PingPong)
        float t = Mathf.PingPong(Time.time * flashSpeed, 1f);
        
        // 빨강(Red)과 파랑(Blue) 사이를 부드럽게 전환 (투명도는 0.5 정도 유지)
        Color policeRed = new Color(1f, 0f, 0f, 0.3f);   // 빨강 (투명도 0.3)
        Color policeBlue = new Color(0f, 0f, 1f, 0.3f);  // 파랑 (투명도 0.3)

        if (backgroundPanel != null)
        {
            backgroundPanel.color = Color.Lerp(policeRed, policeBlue, t);
        }
    }
}