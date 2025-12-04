using UnityEngine;
using UnityEngine.SceneManagement;

public class SpeedTrap : MonoBehaviour
{
    [Header("1. 설정")]
    public float limitSpeed = 20f; // 제한 속도

    [Header("2. 연결할 것들")]
    public GameObject arrestPanel; // 체포 UI
    public SmoothCarController_WheelCurve carScript; // 자동차 스크립트
    public Animator policeAnimator; // 경찰 애니메이터
    public HitchhikerSystem hitchhikerSystem; // Inspector에서 플레이어의 HitchhikerSystem 연결

    [Header("3. 사운드")]
    public AudioSource sirenAudio; // [추가] 사이렌 소리 스피커 연결

    private bool isCaught = false;

    void Start()
    {
        if (arrestPanel != null) arrestPanel.SetActive(false);

        if (hitchhikerSystem == null)
            Debug.LogWarning("⚠️ HitchhikerSystem이 Inspector에서 연결되지 않았습니다!");
    }

    private void OnTriggerStay(Collider other)
    {
        // 이미 잡혔거나 플레이어가 아니면 무시
        if (isCaught || !other.CompareTag("Player")) return;

        // 히치하이커가 탑승했는지 확인
        bool hitchhikerOnBoard = hitchhikerSystem != null && hitchhikerSystem.hasJoined;

        if (hitchhikerOnBoard)
        {
            // 히치하이커 탑승 시 → 속도 초과일 때만 단속
            if (carScript != null)
            {
                float currentSpeed = Mathf.Abs(carScript.currentSpeed);
                if (currentSpeed > limitSpeed)
                {
                    CatchPlayer();
                }
            }
        }
        else
        {
            // 히치하이커 미탑승 시 → 속도와 관계없이 무조건 단속
            CatchPlayer();
        }
    }

    void CatchPlayer()
    {
        isCaught = true;
        Debug.Log("🚨 과속 단속/무조건 단속! 체포되었습니다.");

        // [추가] 사이렌 소리 재생
        if (sirenAudio != null)
        {
            sirenAudio.Play();
        }

        if (policeAnimator != null)
            policeAnimator.SetBool("isBusting", true);

        if (carScript != null)
        {
            carScript.currentSpeed = 0f;
            carScript.enabled = false;
        }

        if (arrestPanel != null)
            arrestPanel.SetActive(true);

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void RestartGame()
    {
        // 시간 멈춤 해제
        Time.timeScale = 1f; 
        
        // 현재 씬 재시작
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToStartMenu()
    {
        // 시간 멈춤 해제
        Time.timeScale = 1f;

        // 스타트 페이지로 이동
        SceneManager.LoadScene("StartPage"); 
    }
}