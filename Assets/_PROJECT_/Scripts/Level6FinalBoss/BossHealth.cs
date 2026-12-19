using UnityEngine;
using UnityEngine.Events;

public class BossHealth : MonoBehaviour
{
    [Header("Health")]
    public float maxHealth = 100f;
    public float currentHealth;
    public bool isDefeated = false;

    [Header("Death")]
    public UnityEvent onDefeated;
    [SerializeField] private LevelAudioController _levelAudio;

    void Start()
    {
        currentHealth = maxHealth;
        isDefeated = false;
    }

    public void TakeDamage(float damage)
    {
        if (isDefeated || damage <= 0)
            return;

        currentHealth = Mathf.Max(0, currentHealth - damage);

        Debug.Log("Boss Health: " + currentHealth);

        BossAttack bossAttack = GetComponent<BossAttack>();

        if (currentHealth <= 0)
        {
            Defeat();
        }
        else if (bossAttack != null)
        {
            bossAttack.StartFight();
        }
    }

    void Defeat()
    {
        isDefeated = true;

        BossAttack bossAttack = GetComponent<BossAttack>();

        if (bossAttack != null && bossAttack.gasSpray != null)
        {
            bossAttack.gasSpray.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );
        }

        onDefeated?.Invoke();
        _levelAudio.StartSelfDestructAlarm();

        if (SelfDestructManager.Instance != null)
        {
            SelfDestructManager.Instance.OnSelfDestructPressed();
        }

        Debug.Log("Astronaut defeated!");
    }

    [ContextMenu("Test Damage")]
    void TestDamage()
    {
        if (Application.isPlaying)
            TakeDamage(20f);
    }
}