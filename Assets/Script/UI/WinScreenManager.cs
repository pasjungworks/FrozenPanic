using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class WinScreenManager : MonoBehaviour
{
    [Header("Win UI")]
    public Button homeBtn;

    private void Start()
    {
        if (homeBtn == null)
        {
            return;
        }
        homeBtn.onClick.RemoveAllListeners();
        homeBtn.onClick.AddListener(GoToMainMenu);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void GoToMainMenu()
    {
        if (GameManager.Instance != null)
        {
            Destroy(GameManager.Instance.gameObject);
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
}
