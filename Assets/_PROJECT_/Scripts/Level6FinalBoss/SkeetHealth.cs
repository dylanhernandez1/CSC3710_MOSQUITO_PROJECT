using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.AI;

public class SkeetHealth : MonoBehaviour
{
    [Header("Health")]
    public float maxHealth = 100f;
    public float currentHealth;
    public Slider healthBar;
    public bool isDefeated;

    [Header("Restart")]
    public Transform checkpoint;
    public GameObject gameOverText;
    public BossAttack bossAttack;

    private PlayerController playerMovement;
    private Vector3 bossStartPosition;
    private Quaternion bossStartRotation;

    // Ragdoll physics
    private Rigidbody rb;
    private RigidbodyConstraints originalConstraints;
    private bool originalGravity;
    private Quaternion originalRotation;

    void Start()
    {
        currentHealth = maxHealth;
        isDefeated = false;

        playerMovement = GetComponent<PlayerController>();
        rb = GetComponent<Rigidbody>();

        bossStartPosition = bossAttack.transform.position;
        bossStartRotation = bossAttack.transform.rotation;

        gameOverText.SetActive(false);

        UpdateHealthBar();
    }

    void Update()
    {
        if (isDefeated && Keyboard.current != null &&
            Keyboard.current.rKey.wasPressedThisFrame)
        {
            RestartFight();
        }
    }

    public void TakeDamage(float damage)
    {
        if (isDefeated)
            return;

        if (bossAttack.bossHealth.isDefeated)
            return;

        currentHealth = Mathf.Max(0, currentHealth - damage);

        UpdateHealthBar();

        if (currentHealth <= 0)
        {
            GameOver();
        }
    }

    void GameOver()
    {
        isDefeated = true;

        // Save normal physics settings
        originalConstraints = rb.constraints;
        originalGravity = rb.useGravity;
        originalRotation = rb.rotation;

        playerMovement.enabled = false;
        bossAttack.StopFight();

        // Activate death physics
        rb.constraints = RigidbodyConstraints.None;
        rb.useGravity = true;
        rb.angularVelocity = new Vector3(2f, 0f, 1f);

        gameOverText.SetActive(true);

        Debug.Log("Game Over!");
    }

    void RestartFight()
    {
        // Reset astronaut position
        NavMeshAgent agent =
            bossAttack.GetComponent<NavMeshAgent>();

        if (!agent.Warp(bossStartPosition))
        {
            Debug.LogError("Could not reset boss to NavMesh.");
            return;
        }

        bossAttack.transform.rotation = bossStartRotation;

        agent.ResetPath();
        agent.isStopped = true;

        // Reset astronaut health
        bossAttack.bossHealth.currentHealth =
            bossAttack.bossHealth.maxHealth;

        bossAttack.bossHealth.isDefeated = false;

        // Restore Skeet physics
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.constraints = originalConstraints;
        rb.useGravity = originalGravity;

        rb.position = checkpoint.position;
        rb.rotation = originalRotation;

        // Reset Skeet health
        currentHealth = maxHealth;
        isDefeated = false;

        UpdateHealthBar();

        gameOverText.SetActive(false);

        playerMovement.enabled = true;

        Debug.Log("Boss fight restarted!");
    }

    void UpdateHealthBar()
    {
        if (healthBar != null)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = currentHealth;
        }
    }

    [ContextMenu("Test Damage")]
    void TestDamage()
    {
        if (Application.isPlaying)
            TakeDamage(20f);
    }
}