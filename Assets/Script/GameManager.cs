using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public Image coldMeterFill;
    public Gradient coldGradient;
    public Image[] coldFrames;
    public GameObject pauseUI;

    public bool IsGameOver { get; set; }
    private bool isPaused = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        InitializeUIReferences();
        UpdateColdMeter(0f, 100f); //initialize cold meter
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        InitializeUIReferences();
        UnpauseGame();
        UpdateColdMeter(0f, 100f); //re-init cold meter after scene load
    }

    private void InitializeUIReferences()
    {
        GameObject pausePanel = GameObject.Find("PauseUI");
        if (pausePanel != null)
        {
            pauseUI = pausePanel;

            pauseUI.SetActive(false);
        }
        else
        {
            Debug.LogWarning("PauseUI not found");
        }

        coldMeterFill = GameObject.Find("ColdMeterFill")?.GetComponent<Image>();
        GameObject framesParent = GameObject.Find("ColdFrames");
        if (framesParent != null)
        {
            coldFrames = new Image[framesParent.transform.childCount];
            for (int i = 0; i < framesParent.transform.childCount; i++)
            {
                coldFrames[i] = framesParent.transform.GetChild(i).GetComponent<Image>();
            }
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !IsGameOver)
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        isPaused = !isPaused;

        if (pauseUI != null)
        {
            pauseUI.SetActive(isPaused);
        }

        Time.timeScale = isPaused ? 0f : 1f;
        Debug.Log($"Game paused: {isPaused}");
    }

    private void UnpauseGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        if (pauseUI != null) pauseUI.SetActive(false);
    }

    public void UpdateColdMeter(float currentCold, float maxCold)
    {
        if (coldMeterFill == null) return;

        float fillPercent = Mathf.Clamp01(currentCold / maxCold);
        coldMeterFill.fillAmount = fillPercent;
        coldMeterFill.color = coldGradient.Evaluate(fillPercent);
        UpdateColdFrames(fillPercent);

        if (fillPercent >= 1f)
        {
            GameOver();
        }
    }

    private void UpdateColdFrames(float fillPercent)
    {
        if (coldFrames == null || coldFrames.Length == 0) return;

        int activeIndex = GetActiveFrameIndex(fillPercent);

        for (int i = 0; i < coldFrames.Length; i++)
        {
            if (coldFrames[i] != null)
            {
                coldFrames[i].gameObject.SetActive(i == activeIndex);
            }
        }
    }

    private int GetActiveFrameIndex(float percent)
    {
        if (percent >= 0.95f) return 4;
        if (percent >= 0.75f) return 3;
        if (percent >= 0.5f) return 2;
        if (percent >= 0.2f) return 1;
        return 0;
    }

    public void GameOver()
    {
        if (IsGameOver) return;

        IsGameOver = true;
        SceneManager.LoadScene(2);
    }

    public void RestartGame()
    {
        IsGameOver = false;
        UnpauseGame();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitToMainMenu()
    {
        IsGameOver = false;
        UnpauseGame();
        SceneManager.LoadScene(0);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }
}