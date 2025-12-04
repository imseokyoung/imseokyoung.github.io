using UnityEngine;

public class PlayerMountSystem : MonoBehaviour
{
    public Transform player;  // 플레이어 오브젝트 (CharacterController 포함)
    public Transform car;     // 차량
    public Transform exitPoint; // 내릴 때 위치 (차 옆쪽)

    private bool isMounted = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (!isMounted)
                MountToCar();
            else
                DismountFromCar();
        }
    }

    void MountToCar()
    {
        // 플레이어 위치를 차량 운전석 위치로 고정
        player.SetParent(car);
        player.localPosition = new Vector3(0, 1.0f, 0.3f); // 운전석 위치
        player.localRotation = Quaternion.identity;

        // 플레이어 이동 시스템 끄기
        player.GetComponent<CharacterController>().enabled = false;
        player.GetComponent<DebugPCMover>().enabled = false;

        isMounted = true;
    }

    void DismountFromCar()
    {
        // 부모 제거
        player.SetParent(null);

        // 내릴 위치로 이동
        player.position = exitPoint.position;
        player.rotation = exitPoint.rotation;

        // 움직임 시스템 다시 켜기
        player.GetComponent<CharacterController>().enabled = true;
        player.GetComponent<DebugPCMover>().enabled = true;

        isMounted = false;
    }
}
