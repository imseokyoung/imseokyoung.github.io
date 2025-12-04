using UnityEngine;
using UnityEngine.UI; // UI를 쓰기 위해 필수

public class HitchhikerSystem : MonoBehaviour
{
    [Header("1. 캐릭터 연결")]
    public GameObject standingNPC;   // 길가에 서 있는 여자 캐릭터
    public GameObject seatedNPC;     // 차 안에 숨겨둔 앉아있는 캐릭터

    [Header("2. UI 연결")]
    public GameObject dialogPanel;   // 대화창 패널 (DialogPanel)

    [Header("3. 설정")]
    public string carTag = "Player"; // 자동차(플레이어)의 태그

    [Header("4. 사운드 설정")]
    public AudioSource myAudio;    // 히치하이커의 오디오 소스
    public AudioClip talkSound;    // 말을 걸었을 때 (G키) 소리
    public AudioClip acceptSound;  // 수락했을 때 (문 닫힘/감사 인사) 소리
    public AudioClip declineSound; // 거절했을 때 (아쉬움/UI 닫힘) 소리

    private bool isNear = false;     // 차가 근처에 있는가?
    public  bool hasJoined = false;  // 이미 탔는가?

    void Start()
    {
        // 시작할 때 상태 초기화
        if (seatedNPC != null) seatedNPC.SetActive(false); // 차 안 모델 숨기기
        if (standingNPC != null) standingNPC.SetActive(true); // 밖 모델 보이기
        if (dialogPanel != null) dialogPanel.SetActive(false); // 대화창 숨기기

        // 오디오 소스가 연결 안 되어있으면 자동으로 찾기
        if (myAudio == null) myAudio = GetComponent<AudioSource>();
    }

    void Update()
    {
        // 이미 탔으면 아무것도 안 함
        if (hasJoined) return;

        // 근처에 있고 G키를 눌렀으며, 대화창이 아직 안 떴을 때
        if (isNear && Input.GetKeyDown(KeyCode.G) && !dialogPanel.activeSelf)
        {
            ShowDialog();
        }
    }

    // 대화창 띄우기
    void ShowDialog()
    {
        dialogPanel.SetActive(true);
        
        // [추가] 대화 시작 소리 반복 재생
        if (myAudio != null && talkSound != null)
        {
            myAudio.clip = talkSound;
            myAudio.loop = true; // 대화창 떠있는 동안 반복
            myAudio.Play();
        }

        // 마우스 커서가 보이게 하고 싶다면 아래 주석 해제
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    // [수락] 버튼에 연결할 함수
    public void OnAccept()
    {
        hasJoined = true;

        // [추가] 반복 재생 중인 대화 소리 끄기
        if (myAudio != null) myAudio.Stop();

        // [추가] 수락 소리 재생 (캐릭터가 사라져도 소리가 남도록 PlayClipAtPoint 사용)
        if (acceptSound != null)
        {
            AudioSource.PlayClipAtPoint(acceptSound, transform.position);
        }

        // 1. 밖의 캐릭터 삭제 (또는 비활성화)
        standingNPC.SetActive(false);

        // 2. 차 안의 캐릭터 등장
        seatedNPC.SetActive(true);

        // 3. UI 끄기
        CloseDialog();

        Debug.Log("히치하이커가 탑승했습니다!");
    }

    // [거절] 버튼에 연결할 함수
    public void OnDecline()
    {
        // [추가] 반복 재생 중인 대화 소리 끄기
        if (myAudio != null) myAudio.Stop();

        // [추가] 거절 소리 재생
        if (myAudio != null && declineSound != null)
        {
            myAudio.PlayOneShot(declineSound);
        }

        CloseDialog();  
        Debug.Log("탑승을 거절했습니다.");
    }

    void CloseDialog()
    {
        dialogPanel.SetActive(false);
        // 마우스 커서 다시 숨기거나 잠그려면 여기에 코드 추가
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    // 트리거 감지 (자동차가 다가왔나?)
    private void OnTriggerEnter(Collider other)
    {
        // 부딪힌 게 자동차(Player 태그)라면
        if (other.CompareTag(carTag)) 
        {
            isNear = true;
            Debug.Log("히치하이커 발견! (F키로 상호작용)");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(carTag))
        {
            isNear = false;
            // 멀어지면 대화창도 끄기
            if (!hasJoined) 
            {
                dialogPanel.SetActive(false);
                // 멀어지면 소리도 끄기
                if (myAudio != null) myAudio.Stop();
            }
        }
    }
}