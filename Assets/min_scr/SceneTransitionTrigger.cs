using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransitionTrigger : MonoBehaviour
{
    [Header("Scene Settings")]
    [Tooltip("씬 전환 모드 선택")]
    public SceneTransitionMode transitionMode = SceneTransitionMode.LoadSpecificScene;

    [Tooltip("전환할 씬 이름 (LoadSpecificScene 모드일 때만 사용)")]
    public string targetSceneName = "NextScene";

    // 씬 전환 모드 열거형
    public enum SceneTransitionMode
    {
        LoadSpecificScene,  // 특정 씬으로 전환
        ReloadCurrentScene  // 현재 씬 다시 로드
    }

    [Header("Trigger Settings")]
    [Tooltip("이 태그를 가진 오브젝트만 씬 전환")]
    public string requiredTag = "Player";

    [Header("Transition Options")]
    [Tooltip("씬 전환 전 대기 시간 (초)")]
    public float delayBeforeTransition = 0f;

    [Tooltip("충돌 시 디버그 메시지 출력")]
    public bool showDebugMessages = true;

    [Header("Optional Effects")]
    [Tooltip("씬 전환 시 재생할 사운드")]
    public AudioClip transitionSound;

    [Tooltip("씬 전환 시 활성화할 파티클")]
    public ParticleSystem transitionEffect;

    private bool isTransitioning = false;

    private void OnTriggerEnter(Collider other)
    {
        // 이미 전환 중이면 무시
        if (isTransitioning)
            return;

        // 태그 확인
        if (other.CompareTag(requiredTag))
        {
            if (showDebugMessages)
                Debug.Log($"✅ '{requiredTag}' 태그 감지! 씬 전환 시작: {targetSceneName}");

            isTransitioning = true;

            // 이펙트 재생
            PlayTransitionEffects();

            // 씬 전환
            if (delayBeforeTransition > 0)
            {
                Invoke(nameof(LoadScene), delayBeforeTransition);
            }
            else
            {
                LoadScene();
            }
        }
        else
        {
            if (showDebugMessages)
                Debug.Log($"❌ 잘못된 태그: {other.tag} (필요: {requiredTag})");
        }
    }

    private void PlayTransitionEffects()
    {
        // 사운드 재생
        if (transitionSound != null)
        {
            AudioSource.PlayClipAtPoint(transitionSound, transform.position);
        }

        // 파티클 재생
        if (transitionEffect != null)
        {
            transitionEffect.Play();
        }
    }

    private void LoadScene()
    {
        if (transitionMode == SceneTransitionMode.ReloadCurrentScene)
        {
            // 현재 씬 다시 로드
            string currentSceneName = SceneManager.GetActiveScene().name;
            if (showDebugMessages)
                Debug.Log($"🔄 현재 씬 재시작: {currentSceneName}");

            SceneManager.LoadScene(currentSceneName);
        }
        else // LoadSpecificScene
        {
            // 특정 씬으로 전환
            if (string.IsNullOrEmpty(targetSceneName))
            {
                Debug.LogError("❌ 씬 이름이 설정되지 않았습니다!");
                return;
            }

            if (Application.CanStreamedLevelBeLoaded(targetSceneName))
            {
                if (showDebugMessages)
                    Debug.Log($"➡️ 씬 전환: {targetSceneName}");

                SceneManager.LoadScene(targetSceneName);
            }
            else
            {
                Debug.LogError($"❌ 씬을 찾을 수 없습니다: {targetSceneName}\nBuild Settings에 씬이 추가되었는지 확인하세요!");
            }
        }
    }

    // Gizmo로 트리거 영역 시각화
    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(0, 1, 0, 0.3f);

        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            if (col is BoxCollider box)
            {
                Gizmos.matrix = transform.localToWorldMatrix;
                Gizmos.DrawCube(box.center, box.size);
            }
            else if (col is SphereCollider sphere)
            {
                Gizmos.DrawSphere(transform.position + sphere.center, sphere.radius);
            }
        }
    }
}