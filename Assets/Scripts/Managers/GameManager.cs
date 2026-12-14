using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public bool gameIsEnded = false;
    public GameObject gameOverUI;
    public GameObject victoryUI;

    private void Awake()
    {
        Instance = this;
        gameOverUI.SetActive(false);
    }

    private void Start()
    {
        gameIsEnded = false;
    }

    public void Retry()
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        InputManager.Instance.menuOpen = false;
    }

    public void MainMenu()
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene("MainMenu");
        InputManager.Instance.menuOpen = false;
    }

    public void GameOver()
    {
        gameIsEnded = true;
        gameOverUI.SetActive(true);
        InputManager.Instance.menuOpen = true;
    }

    public void NextLevel()
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        InputManager.Instance.menuOpen = false;
    }

    public void Victory()
    {
        gameIsEnded = true;
        victoryUI.SetActive(true);
        InputManager.Instance.menuOpen = true;

        switch (SceneManager.GetActiveScene().buildIndex)
        {
            case 1:
                UnlockManager.Instance.level2Unlocked = true;
                break;
            case 2:
                UnlockManager.Instance.level3Unlocked = true;
                break;
            default:
                break;
        }
    }
}
