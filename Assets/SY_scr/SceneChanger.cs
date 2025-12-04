using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections; // 코루틴(대기 기능)을 쓰기 위해 필수!

public class MainMenu : MonoBehaviour
{
    [Header("오디오 설정")]
    public AudioSource audioSource;    // 소리를 재생할 스피커
    public AudioClip mainbgm;         // 평소에 날 UFO 배경음 (Loop)
    public AudioClip engineStartSound; // 시작할 때 날 엔진음 (One Shot)

    void Start()
    {
        // 게임 시작 시 UFO 소리 재생 (반복)
        if (audioSource != null && mainbgm != null)
        {
            audioSource.clip = mainbgm;
            audioSource.loop = true; // 무한 반복
            audioSource.Play();
        }
    }

    // [게임 시작] 버튼에 연결할 함수
    public void PlayGame()
    {
        // 바로 씬을 넘기지 않고, 소리 재생 과정을 시작함
        StartCoroutine(StartSequence());
    }

    // 소리를 다 듣고 넘어가게 해주는 코루틴 함수
    IEnumerator StartSequence()
    {
        // 1. UFO 소리 멈춤
        if (audioSource != null) audioSource.Stop();

        // 2. 엔진 소리 재생
        if (audioSource != null && engineStartSound != null)
        {
            audioSource.loop = false; // 엔진 소리는 한 번만
            audioSource.PlayOneShot(engineStartSound);
            
            // 3. 엔진 소리 길이만큼 대기 (이게 제일 중요!)
            yield return new WaitForSeconds(engineStartSound.length);
        }
        else
        {
            // 소리가 없으면 1초만 기다림
            yield return new WaitForSeconds(1f);
        }

        // 4. 기다림이 끝나면 씬 이동
        // "Main"을 본인의 실제 게임 씬 이름으로 확인하세요!
        SceneManager.LoadScene("Main");
    }

    public void QuitGame()
    {
        SceneManager.LoadScene("StartPage");
        Debug.Log("게임 종료!");
        Application.Quit();
    }

    public void ExitGame()
    {
        Debug.Log("게임 종료 버튼 눌림!"); // 확인용 로그

        #if UNITY_EDITOR
            // 유니티 에디터에서 플레이 중일 때는 플레이 모드를 멈춤
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            // 실제 게임 빌드 파일에서는 게임을 꺼버림
            Application.Quit();
        #endif
    }
}