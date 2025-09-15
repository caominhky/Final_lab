using UnityEngine;

public class PlayerFallCheck : MonoBehaviour
{
    void Update()
    {
        Vector3 viewPos = Camera.main.WorldToViewportPoint(transform.position);

        // Nếu player nằm ngoài vùng nhìn của camera
        if (viewPos.x < 0 || viewPos.x > 1 || viewPos.y < 0 || viewPos.y > 1)
        {
            GameManager.Instance.TriggerGameOver();
        }
    }
}