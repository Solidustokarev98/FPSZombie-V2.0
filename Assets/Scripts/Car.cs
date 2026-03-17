using UnityEngine;

public class Car : MonoBehaviour
{
    public float requiredFuel = 100f;
    private float currentFuelAmount = 0f;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        // Получаем хранилище топлива на игроке
        FuelStorage storage = other.GetComponent<FuelStorage>();
        if (storage == null)
        {
            UIManager.Instance.ShowMessage("У вас нет канистры с топливом!");
            return;
        }

        float availableFuel = storage.GetFuelAmount();
        if (availableFuel <= 0f)
        {
            UIManager.Instance.ShowMessage("У вас нет канистр с топливом!");
            return;
        }

        // Сколько нужно машине
        float need = Mathf.Max(0f, requiredFuel - currentFuelAmount);
        if (need <= 0f)
        {
            UIManager.Instance.ShowMessage("Бак автомобиля уже полон!");
            return;
        }

        // Сколько реально можно перелить
        float fuelToAdd = Mathf.Min(need, availableFuel);

        // Удаляем топливо из хранилища игрока — реализуйте в FuelStorage метод UseFuel
        bool removed = storage.UseFuel(fuelToAdd);
        if (!removed)
        {
            UIManager.Instance.ShowMessage("Не удалось взять топливо из канистр.");
            return;
        }

        currentFuelAmount += fuelToAdd;
        ShowFuelMessage(fuelToAdd);

       if(currentFuelAmount >= requiredFuel)
        {
            // Уровень пройден
            //GameManager.Instance.EndLevel();
            FindObjectOfType<GameManager>().EndLevel();
        }
    }

    private void ShowFuelMessage(float addedFuel)
    {
        UIManager.Instance.ShowMessage($"Заливается {addedFuel} л бензина.");
    }
}
