using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameObject gameOverUI;
    public GameObject winUI;

    private int totalCoins;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        totalCoins = GameObject.FindGameObjectsWithTag("Coin").Length;
    }

    // Goi khi player chet
    public void TriggerGameOver()
    {
        if (gameOverUI != null) gameOverUI.SetActive(true);
        Time.timeScale = 0f;
    }

    // Goi khi bam nut restart
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Goi moi lan an xu
    public void CollectCoin()
    {
        totalCoins--;
        if (totalCoins <= 0)
        {
            WinGame();
        }
    }

    // Goi khi an het xu
    void WinGame()
    {
        if (winUI != null) winUI.SetActive(true);
        Time.timeScale = 0f;
        Debug.Log("Ban da thang!");
    }
}