using UnityEngine;

public class PortalTeleporter : MonoBehaviour
{
    [Header("PortalB.transform")]
    public Transform diemDich;

    [Header("Am thanh teleport (tuy chon)")]
    public AudioClip teleportSound;

    [Header("Thoi gian cooldown sau khi teleport")]
    public float cooldownTime = 1f;

    private bool canTeleport = true;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && canTeleport)
        {
            StartCoroutine(TeleportWithCooldown(collision.transform));
        }
    }

    private System.Collections.IEnumerator TeleportWithCooldown(Transform player)
    {
        canTeleport = false;

        // Doi vi tri player ra khoi trigger mot chut
        Vector3 offset = new Vector3(3f, 0, 0);
        player.position = diemDich.position + offset;

        // Phat am thanh
        if (teleportSound != null && AudioManager.Instance != null)
        {
            AudioManager.Instance.GetComponent<AudioSource>().PlayOneShot(teleportSound);
        }

        Debug.Log("Player da duoc teleport den: " + diemDich.name);

        // cooldown
        yield return new WaitForSeconds(cooldownTime);
        canTeleport = true;
    }
}