using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject levelSelector;
    [SerializeField] private GameObject level2Btn;
    [SerializeField] private GameObject level3Btn;

    private void Awake()
    {
        levelSelector.SetActive(false);
    }

    public void TogglePlay()
    {
        if (UnlockManager.Instance.level2Unlocked)
        {
            level2Btn.SetActive(true);
        }
        if (UnlockManager.Instance.level3Unlocked)
        {
            level3Btn.SetActive(true);
        }

        levelSelector.SetActive(!levelSelector.activeSelf);
        mainPanel.SetActive(!mainPanel.activeSelf);
    }

    public void LoadLevel(int level)
    {
        SceneManager.LoadScene(level);
    }

    public void Quit()
    {
        Application.Quit();
    }
}
