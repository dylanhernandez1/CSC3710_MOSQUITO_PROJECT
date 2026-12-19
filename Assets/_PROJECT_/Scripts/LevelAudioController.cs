using UnityEngine;

public class LevelAudioController : MonoBehaviour
{
    // Fields

    [Header("Music Sources")]
    [SerializeField] private AudioSource _backgroundMusic;
    [SerializeField] private AudioSource _elevatorMusic;
    [SerializeField] private AudioSource _bossMusic;

    [Header("Sound Effect Sources")]
    [SerializeField] private AudioSource _selfDestructAlarm;

    // Properties

    // Events / Delegates

    // Monobehaviour Methods (Awake, Start, Update, ...)

    private void Start()
    {
        PlayBackgroundMusic();
    }

    // Public Methods

    public void PlayBackgroundMusic()
    {
        PlayLoop(_backgroundMusic);
    }

    public void PlayElevatorMusic()
    {
        StopSource(_backgroundMusic);
        PlayLoop(_elevatorMusic);
    }

    public void StopElevatorMusic()
    {
        StopSource(_elevatorMusic);
    }

    public void StartBossMusic()
    {
        StopSource(_backgroundMusic);
        StopSource(_elevatorMusic);
        PlayLoop(_bossMusic);
    }

    public void StopBossMusic()
    {
        StopSource(_bossMusic);
    }

    public void StartSelfDestructAlarm()
    {
        PlayLoop(_selfDestructAlarm);
    }

    public void StopSelfDestructAlarm()
    {
        StopSource(_selfDestructAlarm);
    }

    // Private Methods

    private void PlayLoop(AudioSource audioSource)
    {
        if (audioSource != null && !audioSource.isPlaying)
        {
            audioSource.Play();
        }
    }

    private void StopSource(AudioSource audioSource)
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }
}