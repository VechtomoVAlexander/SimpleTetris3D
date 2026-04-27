using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI linesText;
    public TextMeshProUGUI levelText;

    
    [SerializeField] private int linesPerLevel = 10;

    [Header("SpeedLvl")]
    [SerializeField] private float level1Speed = 0.48f;
    [SerializeField] private float level2Speed = 0.48f;
    [SerializeField] private float level3Speed = 0.38f;
    [SerializeField] private float level4Speed = 0.33f;
    [SerializeField] private float level5Speed = 0.28f;
    [SerializeField] private float level6Speed = 0.23f;
    [SerializeField] private float level7Speed = 0.18f;
    [SerializeField] private float level8Speed = 0.13f;
    [SerializeField] private float level9Speed = 0.08f;
    [SerializeField] private float level10Speed = 0.06f;

    public static ScoreManager Instance;

    private int score = 0;
    private int lines = 0;
    private int level = 1;

    private float[] fallSpeeds;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            fallSpeeds = new float[] {
                level1Speed, level2Speed, level3Speed, level4Speed, level5Speed,
                level6Speed, level7Speed, level8Speed, level9Speed, level10Speed
            };
            UpdateUI();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddScore(int linesCleared)
    {
        int points = 0;
        switch (linesCleared)
        {
            case 1: points = 100 * level; break;
            case 2: points = 300 * level; break;
            case 3: points = 500 * level; break;
            case 4: points = 800 * level; break;
        }
        score += points;

        lines += linesCleared;
        CheckLevelUp();
        UpdateUI();
    }

    private void CheckLevelUp()
    {
        int newLevel = Mathf.Min(10, (lines / linesPerLevel) + 1);
        if (newLevel > level)
        {
            level = newLevel;
        }
    }

    public int GetScore() => score;
    public int GetLines() => lines;
    public int GetLevel() => level;
    public float GetFallSpeed() => fallSpeeds[level - 1];
    public int GetLinesPerLevel() => linesPerLevel;

    public void ResetScore()
    {
        score = 0;
        lines = 0;
        level = 1;
        UpdateUI();
    }

    private void UpdateUI()
    {
        scoreText.text = "0" + score;
        linesText.text = "0" + lines;
        levelText.text = "0" + level;
    }
}