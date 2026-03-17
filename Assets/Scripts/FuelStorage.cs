using UnityEngine;

public class FuelStorage : MonoBehaviour
{
    public static FuelStorage Instance { get; private set; }

    public float maxCanister = 100f;
    public float fuelInCanister = 0f; // 0 = нет канистры

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public bool HasCanister()
    {
        return fuelInCanister > 0f;
    }

    public void AddFuel(float amount)
    {
        fuelInCanister = Mathf.Clamp(fuelInCanister + amount, 0f, maxCanister);
    }

    public void SetFuel(float amount)
    {
        fuelInCanister = Mathf.Clamp(amount, 0f, maxCanister);
    }

    public bool UseFuel(float amount)
    {
        if (fuelInCanister >= amount)
        {
            fuelInCanister -= amount;
            return true;
        }
        return false;
    }

    public float GetFuelAmount() => fuelInCanister;
}
