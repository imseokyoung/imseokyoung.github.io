using UnityEngine;
using UnityEngine.AI;

public class GasWorkerAI : MonoBehaviour
{
    [Header("1. 연결할 것들")]
    public Animator anim;           // 직원의 애니메이터
    public NavMeshAgent agent;      // 직원의 네비게이션
    public Transform fuelPoint;     // 걸어갈 목적지 (FuelPoint)

    public AudioSource workerAudio; // 직원의 목소리/효과음 스피커
    public AudioClip refuelSound;   // '꿀럭꿀럭' 주유 소리 파일

    private bool isWorking = false; // 이미 일하고 있는지 체크
    private bool hasArrived = false; // 도착했는지 체크
    void Start()
    {
        // 시작하면 NavMeshAgent는 일단 껍니다 (앉아있어야 하니까)
        if (agent != null) agent.enabled = false;
        if (workerAudio == null) workerAudio = GetComponent<AudioSource>();
    }

    void Update()
    {
        // 걷는 상태라면 계속 목적지를 향해 가는지 체크
        if (isWorking && agent.enabled && !hasArrived)
        {
            // 목적지에 거의 도착했으면
           if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
            {
                ArrivedAtDestination(); 
            }
        }
    }
    void ArrivedAtDestination()
    {
        hasArrived = true; // 도착함! 더 이상 검사하지 마라.

        // 1. 네비게이션 강제 정지 (미끄러짐 방지)
        if (agent != null)
        {
            agent.isStopped = true; 
            agent.velocity = Vector3.zero; 
            agent.ResetPath();
            agent.enabled = false;
        }

        // 2. ★ 중요 ★ 걷기 애니메이션 즉시 끄기
        if (anim != null) 
        {
            anim.SetBool("IsWalking", false);
        }

        // 3. 주유 소리 재생
        if (workerAudio != null && refuelSound != null)
        {
            workerAudio.PlayOneShot(refuelSound);
            Debug.Log("주유 시작! (소리 재생)");
        }
    }
    // 외부(센서)에서 이 함수를 부르면 직원이 움직임


    public void StartRefuelWork()
    {
        if (isWorking) return; // 이미 일하고 있으면 무시
        isWorking = true;
        hasArrived = false;

        Debug.Log("직원: 어? 손님 오셨네!");

        // 1. 일어나는 애니메이션 재생
        if (anim != null) anim.SetTrigger("StandUp");

        // 2. 일어나는 시간(약 1.5초) 뒤에 걷기 시작하도록 코루틴 실행
        StartCoroutine(MoveRoutine());
    }

    System.Collections.IEnumerator MoveRoutine()
    {
        // 일어나는 애니메이션 시간만큼 대기 (애니메이션 길이에 따라 조절하세요)
        yield return new WaitForSeconds(2.0f); 

        // 3. 걷기 시작
        if (anim != null) anim.SetBool("IsWalking", true);
        
        // 4. 이동 기능 켜고 목적지로 출발
        if (agent != null)
        {
            agent.enabled = true;
            agent.isStopped = false; // 다시 이동 가능하게 설정
            agent.SetDestination(fuelPoint.position);
        }
    }
}