
using UnityEngine;
using TMPro;

public class PointManager : MonoBehaviour
{
    public static PointManager instance;

    [Header("UI")]
    public TMP_Text pointText;

    private int points = 0;
    private int totalPoints = 0;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        UpdatePointUI();
    }

    // Every Shard registers itself in Start,
    // so the total always matches what is in the scene.
    public void RegisterShard()
    {
        totalPoints++;
        UpdatePointUI();
    }

    public void AddPoint()
    {
        points++;
        UpdatePointUI();
    }

    public string GetPointText()
    {
        return points + " / " + totalPoints;
    }

    void UpdatePointUI()
    {
        if (pointText != null)
            pointText.text = GetPointText();
    }
}
