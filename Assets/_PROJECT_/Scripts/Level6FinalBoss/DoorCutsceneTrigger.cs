using UnityEngine;
using UnityEngine.Playables;

public class DoorCutsceneTrigger : MonoBehaviour
{
    [Header("References")]
    public PlayableDirector timeline;
    public PlayerController playerMovement;
    public Camera mainCamera;
    public GameObject cutsceneCamera;
    [SerializeField] private LevelAudioController _levelAudio;

    [Header("Boss Fight UI")]
    public GameObject bossHealthBar;
    public GameObject skeetHealthBar;

    private bool hasPlayed = false;

    void Start()
    {
        timeline.stopped += EndCutscene;

        bossHealthBar.SetActive(false);
        skeetHealthBar.SetActive(false);
    }

    void OnTriggerStay(Collider other)
    {
        if (hasPlayed)
            return;

        PlayerController player =
            other.GetComponentInParent<PlayerController>();

        if (player == null || player != playerMovement)
            return;

        hasPlayed = true;

        playerMovement.enabled = false;
        mainCamera.enabled = false;
        cutsceneCamera.SetActive(true);

        timeline.Play();
    }

    void EndCutscene(PlayableDirector director)
    {
        if (!hasPlayed)
            return;

        cutsceneCamera.SetActive(false);
        mainCamera.enabled = true;
        playerMovement.enabled = true;

        bossHealthBar.SetActive(true);
        skeetHealthBar.SetActive(true);
        _levelAudio.StartBossMusic();
    }

    void OnDestroy()
    {
        if (timeline != null)
            timeline.stopped -= EndCutscene;
    }
}