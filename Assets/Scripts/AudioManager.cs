using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Hieu ung am thanh")]
    public AudioClip jumpSound;
    public AudioClip portalInSound;
    public AudioClip coinSound;

    [Header("Nhac nen")]
    public AudioClip backgroundMusic;

    private AudioSource audioSource;

    void Awake()
    {
        // Singleton de dung toan cuc
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Giu lai khi chuyen scene
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Dam bao co AudioSource
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;
    }

    void Start()
    {
        PlayBackgroundMusic();
    }

    public void PlayJumpSound()
    {
        Play(jumpSound);
    }

    public void PlayPortalInSound()
    {
        Play(portalInSound);
    }

    public void PlayCoinSound()
    {
        Play(coinSound);
    }

    public void PlayBackgroundMusic()
    {
        if (backgroundMusic != null)
        {
            audioSource.clip = backgroundMusic;
            audioSource.loop = true;
            audioSource.Play();
        }
    }

    private void Play(AudioClip clip)
    {
        if (clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
        else
        {
            Debug.LogWarning("Am thanh chua duoc gan!");
        }
    }
}