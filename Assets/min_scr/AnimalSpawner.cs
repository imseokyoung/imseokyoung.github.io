using UnityEngine;

public class AnimalSpawner : MonoBehaviour
{
    [Header("스폰할 동물 프리팹")]
    public GameObject animalPrefab;

    [Header("스폰 위치(Transform 또는 Vector3)")]
    public Transform spawnPoint;

    [Header("한 번만 스폰")]
    public bool spawnOnce = true;

    private bool hasSpawned = false;

    private void OnTriggerEnter(Collider other)
    {
        // "Car" 태그를 가진 오브젝트만 반응
        if (other.CompareTag("Player"))
        {
            if (spawnOnce && hasSpawned)
                return;

            SpawnAnimal();
        }
    }

    void SpawnAnimal()
    {
        if (animalPrefab == null || spawnPoint == null)
        {
            Debug.LogWarning("AnimalSpawner: Prefab 또는 SpawnPoint가 설정되지 않음!");
            return;
        }

        Instantiate(animalPrefab, spawnPoint.position, spawnPoint.rotation);

        hasSpawned = true;

        Debug.Log("동물 스폰 완료!");
    }
}
