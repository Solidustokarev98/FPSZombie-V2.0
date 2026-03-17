using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public void ResumeButton()
    {
        // Возвращаемся к игре, вызвав GameManager для возобновления игры
       // FindObjectOfType<GameManager>().ResumeGame();
    }

    public void ExitButton()
    {
        // Загружаем главную сцену меню
        SceneManager.LoadScene("MainMenu"); // Поменяйте на имя вашей главной сцены
    }
}