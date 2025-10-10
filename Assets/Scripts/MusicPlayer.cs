using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    private static MusicPlayer instance;
    public static MusicPlayer Instance => instance;

    public AudioSource musicSource;
    public AudioSource sfxSource;
    public AudioSource guardTriggerSource;

    public AudioClip mainMenu;
    public AudioClip forest;
    public AudioClip mainHall;
    public AudioClip hallway;
    public AudioClip escape;
    public AudioClip WinCutScene;

    public AudioClip guardTrigger;
    public AudioClip guardAttack;
    
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            if (musicSource == null)
            {
                musicSource = gameObject.AddComponent<AudioSource>();
                musicSource.loop = true;
                musicSource.volume = 0.7f;
            }

            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
                sfxSource.loop = false;
                sfxSource.volume = 1.0f;
            }


            if (guardTriggerSource == null)
            {
                guardTriggerSource = gameObject.AddComponent<AudioSource>();
                guardTriggerSource.loop = false;
                guardTriggerSource.volume = 1.0f;
                guardTriggerSource.clip = guardTrigger;
            }
        }
        else
        {
            Destroy(gameObject); 
        }
    }

    public void PlayMainMenu()
    {
        musicSource.clip = mainMenu;
        musicSource.Play();
    }

    public void PlayForest()
    {
        musicSource.clip = forest;
        musicSource.Play();
    }

    public void PlayMainHall()
    {
        musicSource.clip = mainHall;
        musicSource.Play();
    }

    public void PlayHallway()
    {
        musicSource.clip = hallway;
        musicSource.Play();
    }

    public void PlayEscape()
    {
        musicSource.clip = escape;
        musicSource.Play();
    }

    public void PlayWinCutScene()
    {
        musicSource.clip = WinCutScene;
        musicSource.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip);
    }

    public void PlayGuardAttack()
    {
        PlaySFX(guardAttack);
    }

    public void PlayGuardTrigger()
    {
        if (!guardTriggerSource.isPlaying)
            guardTriggerSource.Play();

    }

}

