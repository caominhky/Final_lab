using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    public int currentScore = 0;
    public TextMeshProUGUI scoreText;

    private void Awake()
    {
        // Singleton pattern
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Giữ lại khi chuyển scene
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        currentScore = 0; 
        PlayerPrefs.DeleteKey("SavedScore"); 
        UpdateScoreUI();
    }


    public void AddScore(int amount)
    {
        currentScore += amount;
        UpdateScoreUI();

        // Lưu điểm
        PlayerPrefs.SetInt("SavedScore", currentScore);
        PlayerPrefs.Save();
    }

    public void ResetScore()
    {
        currentScore = 0;
        UpdateScoreUI();
        PlayerPrefs.SetInt("SavedScore", 0);
        PlayerPrefs.Save();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + currentScore;
        }
    }
}

//Tải điểm đã lưu
//currentScore = PlayerPrefs.GetInt("SavedScore", 0);
//UpdateScoreUI();