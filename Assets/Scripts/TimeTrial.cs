using UnityEngine;
using UnityEngine.UI;

public class TimeTrial : MonoBehaviour
{
    public float requiredTime = 60f; // требуемое время
    private float timer;

    public Text timerText; // ссылка на UI Text

    void Start()
    {
        timer = 0f;

        if (timerText == null)
        {
            Debug.LogError("Пожалуйста, назначьте компонент Text в инспекторе");
        }
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= requiredTime)
        {
            GameOver();
            enabled = false;
        }

        // Обновляем отображение оставшегося времени
        float remainingTime = Mathf.Clamp(requiredTime - timer, 0, requiredTime);
        int minutes = Mathf.FloorToInt(remainingTime / 60);
        int seconds = Mathf.FloorToInt(remainingTime % 60);

        // Форматируем строку времени
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    void GameOver()
    {
        FindObjectOfType<GameManager>().GameOver();
    }
}
