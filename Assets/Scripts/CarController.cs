using UnityEngine;

public class CarController : MonoBehaviour
{
    [Header("Скорости")]
    public float acceleration = 10f; // Ускорение
    public float steering = 5f; // Скорость поворота
    public float maxSpeed = 20f; // Максимальная скорость
    public float brakeForce = 15f; // Сила торможения

    private float currentSpeed = 0f; // Текущая скорость

    void Update()
    {
        HandleMovement();
    }

    void HandleMovement()
    {
        // Получаем оси ввода
        float moveInput = Input.GetAxis("Vertical"); // Вперед/назад
        float turnInput = Input.GetAxis("Horizontal"); // Влево/вправо

        // Управление ускорением
        if (moveInput > 0)
        {
            currentSpeed += acceleration * Time.deltaTime; // Ускоряем
        }
        else if (moveInput < 0)
        {
            currentSpeed -= brakeForce * Time.deltaTime; // Тормозим
        }

        // Ограничиваем максимальную скорость
        currentSpeed = Mathf.Clamp(currentSpeed, -maxSpeed, maxSpeed);

        // Применяем движение
        transform.Translate(Vector3.forward * currentSpeed * Time.deltaTime);

        // Поворот автомобиля
        if (currentSpeed != 0)
        {
            float rotation = turnInput * steering * Time.deltaTime * (currentSpeed / maxSpeed); // Учитывая скорость автомобиля
            transform.Rotate(Vector3.up, rotation);
        }

        // Добавляем рендер для замедления при отпускании кнопки ускорения
        if (moveInput == 0 && currentSpeed > 0)
        {
            currentSpeed -= brakeForce * Time.deltaTime; // Плавное замедление
        }
        else if (moveInput == 0 && currentSpeed < 0)
        {
            currentSpeed += brakeForce * Time.deltaTime; // Плавное замедление
        }
    }
}