
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class LevelManager : MonoBehaviour
{
    public static LevelManager instance;

    [Header("Level Info")]
    public int levelNumber = 1;
    public string levelName = "The Outer Rift";

    [Header("References")]
    public PlayerController player;
    public LevelTimer levelTimer;

    [Header("HUD")]
    public TMP_Text levelNumberText;
    public TMP_Text levelNameText;

    [Header("Intro")]
    public CanvasGroup introGroup;
    public TMP_Text introNumberText;
    public TMP_Text introNameText;
    public float introTime = 1.6f;

    [Header("Complete Panel")]
    public CanvasGroup completePanel;
    public TMP_Text completeTitleText;
    public TMP_Text completeStatsText;
    public TMP_Text nextButtonText;

    [Header("Pause Panel")]
    public CanvasGroup pausePanel;

    [Header("Fail")]
    public CanvasGroup failGroup;
    public TMP_Text failText;
    public float restartDelay = 0.8f;

    private bool levelEnded = false;
    private bool levelCompleted = false;
    private bool isPaused = false;

    void Awake()
    {
        instance = this;
        Time.timeScale = 1f;
    }

    void Start()
    {
        string number = "LEVEL " + levelNumber.ToString("00");

        levelNumberText.text = number;
        levelNameText.text = levelName;

        introNumberText.text = number;
        introNameText.text = levelName;

        ShowGroup(completePanel, false);
        ShowGroup(pausePanel, false);
        ShowGroup(failGroup, false);

        StartCoroutine(PlayIntro());
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !levelEnded)
            TogglePause();

        if (Input.GetKeyDown(KeyCode.R) && !isPaused)
            RestartLevel();

        if (levelCompleted && Input.GetKeyDown(KeyCode.Return))
            NextLevel();
    }

    // Called by every hazard. Falls back to a plain reload
    // so the hazards still work in a scene without a LevelManager.
    public static void ReportPlayerHit()
    {
        if (instance != null)
        {
            instance.FailLevel("Caught in the rift");
        }
        else
        {
            SceneManager.LoadScene(
                SceneManager.GetActiveScene().buildIndex
            );
        }
    }

    public static void ReportLevelEnd()
    {
        if (instance != null)
        {
            instance.CompleteLevel();
            return;
        }

        int nextScene = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextScene < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(nextScene);
    }

    public void FailLevel(string reason)
    {
        if (levelEnded)
            return;

        levelEnded = true;
        StopGameplay();

        failText.text = reason;
        StartCoroutine(FailRoutine());
    }

    public void CompleteLevel()
    {
        if (levelEnded)
            return;

        levelEnded = true;
        levelCompleted = true;
        StopGameplay();

        bool isLastLevel = SceneManager.GetActiveScene().buildIndex + 1 >=
                           SceneManager.sceneCountInBuildSettings;

        completeTitleText.text = isLastLevel
            ? "All rifts sealed"
            : "Rift sealed";

        nextButtonText.text = isLastLevel ? "Play again" : "Next level";

        string timeLeft = levelTimer != null
            ? levelTimer.GetTimeText()
            : "--:--";

        string shards = PointManager.instance != null
            ? PointManager.instance.GetPointText()
            : "0 / 0";

        completeStatsText.text =
            "Time left  " + timeLeft + "      Keys  " + shards;

        StartCoroutine(FadeGroup(completePanel, true, 0.35f));
    }

    public void NextLevel()
    {
        Time.timeScale = 1f;

        int nextScene = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextScene >= SceneManager.sceneCountInBuildSettings)
            nextScene = 0;

        SceneManager.LoadScene(nextScene);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void TogglePause()
    {
        isPaused = !isPaused;

        Time.timeScale = isPaused ? 0f : 1f;
        ShowGroup(pausePanel, isPaused);
    }

    void StopGameplay()
    {
        if (player != null)
            player.enabled = false;

        if (levelTimer != null)
            levelTimer.StopTimer();
    }

    IEnumerator PlayIntro()
    {
        ShowGroup(introGroup, true);
        introGroup.blocksRaycasts = false;

        yield return new WaitForSeconds(introTime);

        yield return FadeGroup(introGroup, false, 0.6f);
    }

    IEnumerator FailRoutine()
    {
        yield return FadeGroup(failGroup, true, 0.15f);

        yield return new WaitForSecondsRealtime(restartDelay);

        RestartLevel();
    }

    IEnumerator FadeGroup(CanvasGroup group, bool show, float duration)
    {
        float start = group.alpha;
        float end = show ? 1f : 0f;
        float time = 0f;

        group.interactable = show;
        group.blocksRaycasts = show;

        while (time < duration)
        {
            time += Time.unscaledDeltaTime;
            group.alpha = Mathf.Lerp(start, end, time / duration);
            yield return null;
        }

        group.alpha = end;
    }

    void ShowGroup(CanvasGroup group, bool show)
    {
        group.alpha = show ? 1f : 0f;
        group.interactable = show;
        group.blocksRaycasts = show;
    }
}
