using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public Button startButton;
    public Button continueButton;
    public Button exitButton;

    void Start()
    {
        // Проверяем наличие сохранения
        if (PlayerPrefs.HasKey("LastLevel"))
        {
            continueButton.gameObject.SetActive(true);  // Показываем кнопку "Continue"
        }
        else
        {
            continueButton.gameObject.SetActive(false); // Скрываем ее если нет сохранения
        }

        // Назначаем действия
        startButton.onClick.AddListener(StartGame);
        continueButton.onClick.AddListener(ContinueGame);
        exitButton.onClick.AddListener(ExitGame);
    }

    // Метод для начала новой игры (начинает с первого уровня)
    void StartGame()
    {
        // Обнуляем прогресс, если хотите начать заново
        PlayerPrefs.DeleteKey("LastLevel");
        SceneManager.LoadScene("FirstLevel");
    }

    // Метод для продолжения игры
    void ContinueGame()
    {
        if (PlayerPrefs.HasKey("LastLevel"))
        {
            string levelName = PlayerPrefs.GetString("LastLevel");
            SceneManager.LoadScene(levelName);
        }
        else
        {
            Debug.Log("Нет сохраненной игры для продолжения");
        }
    }

    // Метод для выхода из игры
    void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}