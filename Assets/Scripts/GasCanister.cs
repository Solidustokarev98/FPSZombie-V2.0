using UnityEngine;
using UnityEngine.UI;

public class GasCanister : MonoBehaviour
{
    public float fuelAmount = 20f;
    public Text GasMessage;
    private float GasCount;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        // получить компонент хранения топлива на игроке
        FuelStorage storage = other.GetComponent<FuelStorage>();
        if (storage == null)
        {
            Debug.LogWarning("У игрока нет FuelStorage");
            return;
        }

        if (storage.GetFuelAmount() >= storage.maxCanister)
        {
            Debug.Log("Канистра у игрока уже полная — не подбираем");
            return;
        }

        storage.AddFuel(fuelAmount);
        Destroy(gameObject);
        GasCount = storage.GetFuelAmount();
        // UI: сообщение через ваш UIManager
        Debug.Log($"fuelAmount перед отправкой: {GasCount}");
        UIManager.Instance?.ShowMessage($"Подобрано: {GasCount} л бензина");
        /*if (!GasMessage)
        {
            try
            {
                GasMessage = GameObject.Find("GasMessage").GetComponent<TextMesh>();
            }
            catch (System.Exception ex)
            {
                print("Couldnt find the GasMessage ->" + ex.StackTrace.ToString());
            }
        }
        else
            GasMessage.text = fuelAmount.ToString();*/
    }
}
