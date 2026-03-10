using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndScreenManager : MonoBehaviour
{
    [Header("End UI")]
    public Button restartBtn;
    public Button homeBtn;

    private void Start()
    {
        if (restartBtn == null || homeBtn == null)
        {
            Debug.LogError("Button references not set in EndScreenManager!");
            return;
        }

        restartBtn.onClick.RemoveAllListeners();
        homeBtn.onClick.RemoveAllListeners();

        restartBtn.onClick.AddListener(RestartGame);
        homeBtn.onClick.AddListener(QuitToMainMenu);

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RestartGame()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.IsGameOver = false;
            GameManager.Instance.UpdateColdMeter(0f, 100f);
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
    }

    public void QuitToMainMenu()
    {
        Time.timeScale = 1f;

        if (GameManager.Instance != null)
        {
            Destroy(GameManager.Instance.gameObject);
        }

        SceneManager.LoadScene(0);
    }

    private void OnDestroy()
    {
        if (restartBtn != null) restartBtn.onClick.RemoveAllListeners();
        if (homeBtn != null) homeBtn.onClick.RemoveAllListeners();
    }
}
