
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class LevelTimer : MonoBehaviour
{
    [Header("Timer Settings")]
    public float timeLimit = 60f;
    public float warningTime = 10f;

    [Header("UI")]
    public TMP_Text timerText;
    public Color normalColor = Color.white;
    public Color warningColor = new Color(1f, 0.36f, 0.3f);

    private float timeRemaining;
    private bool timerEnded = false;

    void Start()
    {
        timeRemaining = timeLimit;
        UpdateTimerUI();
    }

    void Update()
    {
        if (timerEnded)
            return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0)
        {
            timeRemaining = 0;
            timerEnded = true;

            UpdateTimerUI();

            RestartLevel();
            return;
        }

        UpdateTimerUI();
    }

    public void StopTimer()
    {
        timerEnded = true;
    }

    public string GetTimeText()
    {
        int minutes = Mathf.FloorToInt(timeRemaining / 60);
        int seconds = Mathf.FloorToInt(timeRemaining % 60);

        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    void UpdateTimerUI()
    {
        timerText.text = GetTimeText();

        timerText.color = timeRemaining <= warningTime
            ? warningColor
            : normalColor;
    }

    void RestartLevel()
    {
        if (LevelManager.instance != null)
        {
            LevelManager.instance.FailLevel("Out of time");
            return;
        }

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
