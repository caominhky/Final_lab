using UnityEngine;
using UnityEngine.SceneManagement;

public class Coin : MonoBehaviour
{
    public int coinValue = 10;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Add diem
            ScoreManager.instance.AddScore(coinValue);
            AudioManager.Instance.PlayCoinSound();
            // Huy doi tuong coin
            Destroy(gameObject);
        }
    }
}