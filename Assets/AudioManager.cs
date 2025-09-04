using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioSource bgmSource;
    public AudioSource bgmLoseSource;
    public AudioSource sfxSource;

    public AudioClip collectSFX;

    private void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Optional: Persist across scenes
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        //if (bgmSource != null && !bgmSource.isPlaying)
        //{
        //    bgmSource.loop = true;
        //    bgmSource.Play();
        //}
        SetLoseBGM(false);
    }

    public void PlayCollectSFX()
    {
        if (collectSFX != null)
        {
            sfxSource.PlayOneShot(collectSFX);
        }
    }

    public void SetLoseBGM(bool isLose)
    {
        if (isLose)
        {
            Debug.Log("Switching to Lose BGM");
            if (bgmSource.isPlaying)
            {
                Debug.Log("Stopping normal BGM");
                bgmSource.Stop();
            }

            if (!bgmLoseSource.isPlaying)
            {
                Debug.Log("Playing lose BGM");
                bgmLoseSource.loop = true;
                bgmLoseSource.Play();
            }
        }
        else
        {
            Debug.Log("Switching to Normal BGM");
            if (bgmLoseSource.isPlaying)
            {
                Debug.Log("Stopping lose BGM");
                bgmLoseSource.Stop();
            }

            if (!bgmSource.isPlaying)
            {
                Debug.Log("Playing normal BGM");
                bgmSource.loop = true;
                bgmSource.Play();
            }
        }
    }


}
