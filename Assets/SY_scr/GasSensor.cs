using UnityEngine;

public class GasSensor : MonoBehaviour
{
    public GasWorkerAI worker; // 직원 스크립트 연결

    private void OnTriggerEnter(Collider other)
    {
        // 플레이어 차가 들어오면
        if (other.CompareTag("Player"))
        {
            // 직원에게 "일해라!" 명령
            if (worker != null)
            {
                worker.StartRefuelWork();
            }
        }
    }
}