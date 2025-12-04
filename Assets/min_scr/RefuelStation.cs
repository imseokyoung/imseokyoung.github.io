using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class RefuelStation : MonoBehaviour
{
    [Header("Station Settings")]
    public float refuelRate = 10f;       // 초당 주유량
    public float refuelDelay = 2f;       // 접촉 후 주유 시작까지 딜레이 시간
    public Text infoText;                // UI 텍스트 (선택사항)

    [Header("Visual Feedback")]
    public GameObject refuelIndicator;   // 주유 가능 표시 오브젝트

    private CarFuelSystem currentCar;
    private Coroutine refuelCoroutine;
    private Coroutine delayCoroutine;

    void Start()
    {
        if (refuelIndicator != null)
            refuelIndicator.SetActive(false);

        // Trigger 설정
        Collider col = GetComponent<Collider>();
        if (col != null)
            col.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        CarFuelSystem fuel = other.GetComponent<CarFuelSystem>();
        if (fuel != null)
        {
            currentCar = fuel;

            if (refuelIndicator != null)
                refuelIndicator.SetActive(true);

            if (infoText != null)
            {
                infoText.gameObject.SetActive(true);
                infoText.text = $"{refuelDelay}초 후 주유 시작...";
            }

            // 딜레이 후 주유 시작
            delayCoroutine = StartCoroutine(RefuelDelay());
        }
    }

    private void OnTriggerExit(Collider other)
    {
        CarFuelSystem fuel = other.GetComponent<CarFuelSystem>();
        if (fuel != null && fuel == currentCar)
        {
            currentCar = null;

            if (refuelIndicator != null)
                refuelIndicator.SetActive(false);

            if (infoText != null)
                infoText.gameObject.SetActive(false);

            // 딜레이 중단
            if (delayCoroutine != null)
                StopCoroutine(delayCoroutine);

            // 주유 중단
            if (refuelCoroutine != null)
                StopCoroutine(refuelCoroutine);
        }
    }

    private IEnumerator RefuelDelay()
    {
        yield return new WaitForSeconds(refuelDelay);

        if (currentCar != null)
        {
            refuelCoroutine = StartCoroutine(RefuelProcess());
        }
    }

    private IEnumerator RefuelProcess()
    {
        while (currentCar != null && currentCar.currentFuel < currentCar.maxFuel)
        {
            currentCar.currentFuel += refuelRate * Time.deltaTime;

            if (infoText != null)
                infoText.text = $"자동 주유 중... ({currentCar.currentFuel:F1}/{currentCar.maxFuel:F1})";

            yield return null;
        }

        if (infoText != null)
            infoText.text = "주유 완료!";
    }
}
