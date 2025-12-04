using UnityEngine;

public class CarOverheatSystem : MonoBehaviour
{
    [Header("Engine Temperature Settings")]
    public float engineTemperature = 0f;
    public float maxEngineTemperature = 120f;
    public float overheatStartTemperature = 80f;
    public float overheatShutdownTemperature = 110f; // 엔진 정지 온도
    public float temperatureIncreasePerSecond = 10f;
    public float temperatureDecreasePerSecond = 8f;
    public float coolDelay = 2.0f;
    private float noThrottleTimer = 0f;

    [Header("Engine State")]
    public bool engineRunning = true;

    [Header("Effects")]
    public ParticleSystem smokeEffect;

    [Header("Output Values (for controller)")]
    public float heatSpeedMultiplier = 1f;

    [Header("Reset On Collision (Choose One)")]
    public GameObject resetCollisionObject;
    public string resetCollisionTag = "";

    [Header("Sound Settings")]
    public AudioClip repairSound;   // [추가] 수리 소리 파일 (.mp3, .wav)
    private AudioSource audioSource; // [추가] 소리를 재생할 스피커

    [Header("Instant Overheat On Collision")]
    public GameObject overheatCollisionObject;   // 과열시킬 오브젝트 지정
    public string overheatCollisionTag = "";
         // 또는 특정 태그 지정 (예: "Pedestrian", "Animal")

     void Start()
    {
        // ... (기존 Start 내용) ...

        // [추가] 오디오 소스 컴포넌트 가져오기 (없으면 자동으로 추가)
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }       
    void Update()
    {
        if (!engineRunning)
        {
            heatSpeedMultiplier = 0f;
            return;
        }

        float throttle = Mathf.Abs(Input.GetAxis("Vertical"));

        if (throttle > 0.1f)
        {
            engineTemperature += temperatureIncreasePerSecond * Time.deltaTime;
            noThrottleTimer = 0f;
        }
        else
        {
            noThrottleTimer += Time.deltaTime;
            if (noThrottleTimer > coolDelay)
                engineTemperature -= temperatureDecreasePerSecond * Time.deltaTime;
        }

        engineTemperature = Mathf.Clamp(engineTemperature, 0, maxEngineTemperature);

        if (engineTemperature >= overheatShutdownTemperature)
        {
            engineRunning = false;
            Debug.Log("엔진 정지됨.");
        }

        if (engineTemperature >= overheatStartTemperature)
        {
            if (smokeEffect != null && !smokeEffect.isPlaying)
                smokeEffect.Play();
        }
        else
        {
            if (smokeEffect != null && smokeEffect.isPlaying)
                smokeEffect.Stop();
        }

        if (engineTemperature <= overheatStartTemperature)
        {
            heatSpeedMultiplier = 1f;
        }
        else
        {
            float t = (engineTemperature - overheatStartTemperature) /
                      (maxEngineTemperature - overheatStartTemperature);
            heatSpeedMultiplier = Mathf.Lerp(1f, 0.3f, t);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        bool shouldReset = false;

        if (resetCollisionObject != null &&
            collision.gameObject == resetCollisionObject)
        {
            shouldReset = true;
        }

        if (!string.IsNullOrEmpty(resetCollisionTag) &&
            collision.gameObject.CompareTag(resetCollisionTag))
        {
            shouldReset = true;
        }

        if (shouldReset)
        {
            engineTemperature = 0f;
            noThrottleTimer = 0f;
            engineRunning = true; // 엔진 재시작
            if (smokeEffect != null && smokeEffect.isPlaying)
                smokeEffect.Stop();

            Debug.Log("엔진이 냉각되었습니다!");

            if (audioSource == null)
            {
                Debug.LogError("❌ 오류: AudioSource 컴포넌트가 없습니다!");
            }
            else if (repairSound == null)
            {
                Debug.LogError("❌ 오류: Inspector에 'Repair Sound' 파일이 연결되지 않았습니다!");
            }
            else
            {
                audioSource.PlayOneShot(repairSound);
                Debug.Log("🔊 소리 재생 명령을 내렸습니다! (들려야 정상)");
            }
        }
    }

    public bool IsOverheated()
    {
        return engineTemperature >= overheatShutdownTemperature;
    }

    public void CoolEngine()
    {
        engineTemperature = 0f;
        engineRunning = true;
        noThrottleTimer = 0f;
    }
}