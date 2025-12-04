using UnityEngine;
using UnityEngine.UI;

public class CarFuelSystem : MonoBehaviour
{
    [Header("Fuel Settings")]
    public float maxFuel = 100f;
    public float currentFuel;
    public float fuelConsumptionRate = 10f;
    public float fuelConsumptionAcceleration = 0.1f;

    [Header("UI Settings")]
    public Slider fuelSlider;

    [Header("References")]
    public SmoothCarController_WheelCurve carController;

    // refuelKey 제거
    // public KeyCode refuelKey = KeyCode.F;
    // public float refuelRate = 20f;

    private void Start()
    {
        currentFuel = maxFuel;
        if (fuelSlider != null)
            fuelSlider.maxValue = maxFuel;
    }

    private void Update()
    {
        ConsumeFuel();
        UpdateUI();
    }

    private void ConsumeFuel()
    {
        if (currentFuel <= 0) return;
        if (carController == null) return;

        float speedFactor = Mathf.Abs(carController.currentSpeed);
        float accelConsumption = Mathf.Abs(Input.GetAxis("Vertical")) * fuelConsumptionAcceleration;

        currentFuel -= (fuelConsumptionRate * Time.deltaTime + accelConsumption) * (speedFactor / carController.maxSpeed);
        currentFuel = Mathf.Clamp(currentFuel, 0, maxFuel);
    }

    private void UpdateUI()
    {
        if (fuelSlider != null)
            fuelSlider.value = currentFuel;
    }

    /// <summary>
    /// RefuelStation에서 호출할 자동 주유 함수
    /// </summary>
    public void Refuel(float amount)
    {
        currentFuel += amount;
        currentFuel = Mathf.Clamp(currentFuel, 0, maxFuel);
    }

    public bool IsOutOfFuel() => currentFuel <= 0;
    public bool IsFuelLow() => currentFuel < maxFuel * 0.2f;

    // isNearRefuelStation, F키 관련 코드 제거
}
