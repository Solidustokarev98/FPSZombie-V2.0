using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.EventSystems;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI Elements")]
    public Image blackScreen;
    public Text startLevelText;
    public Text endLevelText;
    public Text gameOverText;

    [Header("Pause Menu")]
    public GameObject pauseMenu;
    public Button resumeButton;
    public Button exitButton;

    [Header("Timings")]
    public float fadeDuration = 1f;
    public float messageDuration = 2f;

    [Header("Next Level Configuration")]
    public string nextLevel; // Устанавливается в инспекторе

    private bool levelStarted = false;
    private bool isPaused = false;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        blackScreen.gameObject.SetActive(true);
        startLevelText.gameObject.SetActive(true);
        endLevelText.gameObject.SetActive(false);
        gameOverText.gameObject.SetActive(false);
        blackScreen.color = new Color(0, 0, 0, 1f);

        pauseMenu.SetActive(false);
        resumeButton.onClick.AddListener(ResumeGame);
        exitButton.onClick.AddListener(ExitToMainMenu);
    }

    void Update()
    {
        if (!levelStarted && Input.GetKeyDown(KeyCode.Space))
        {
            StartCoroutine(FadeOutStartScreen());
        }

        if (levelStarted)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (isPaused)
                    ResumeGame();
                else
                    PauseGame();
            }
        }
    }

    IEnumerator FadeOutStartScreen()
    {
        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, timer / fadeDuration);
            blackScreen.color = new Color(0, 0, 0, alpha);
            startLevelText.color = new Color(startLevelText.color.r, startLevelText.color.g, startLevelText.color.b, alpha);
            yield return null;
        }
        blackScreen.gameObject.SetActive(false);
        startLevelText.gameObject.SetActive(false);
        levelStarted = true;
    }

    public void EndLevel()
    {
        StartCoroutine(EndLevelRoutine(nextLevel));
    }

    IEnumerator EndLevelRoutine(string nextLevel)
    {
        blackScreen.gameObject.SetActive(true);
        endLevelText.gameObject.SetActive(true);

        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;
            float alpha = Mathf.Lerp(0f, 1f, timer / fadeDuration);
            blackScreen.color = new Color(0, 0, 0, alpha);
            endLevelText.color = new Color(endLevelText.color.r, endLevelText.color.g, endLevelText.color.b, alpha);
            yield return null;
        }

        yield return new WaitForSeconds(messageDuration);
        SceneManager.LoadScene(nextLevel);
    }

    public void GameOver()
    {
        StartCoroutine(GameOverRoutine());
    }

    IEnumerator GameOverRoutine()
    {
        blackScreen.gameObject.SetActive(true);
        gameOverText.gameObject.SetActive(true);
        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;
            float alpha = Mathf.Lerp(0f, 1f, timer / fadeDuration);
            blackScreen.color = new Color(0, 0, 0, alpha);
            gameOverText.color = new Color(gameOverText.color.r, gameOverText.color.g, gameOverText.color.b, alpha);
            yield return null;
        }
        yield return new WaitForSeconds(messageDuration);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void PauseGame()
    {
        isPaused = true;
        pauseMenu.SetActive(true);
        Time.timeScale = 0f;
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(resumeButton.gameObject);
    }

    public void ResumeGame()
    {
        isPaused = false;
        pauseMenu.SetActive(false);
        Time.timeScale = 1f;
    }

    public void ExitToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
    private void OnDisable()
    {
        // На всякий случай при отключении объекта возвращаем таймскейл в норму
        Time.timeScale = 1f;
    }
}