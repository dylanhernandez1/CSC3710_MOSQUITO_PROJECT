using UnityEngine;

[DefaultExecutionOrder(100)]
public class GasDamage : MonoBehaviour
{
    [Header("Damage")]
    public SkeetHealth playerHealth;
    public float damagePerSecond = 30f;
    public float hitRadius = 1.5f;

    [Header("Debug")]
    public int activeParticles;
    public float closestDistance = -1f;
    public bool touchingGas;

    private ParticleSystem gas;
    private BoxCollider playerCollider;
    private ParticleSystem.Particle[] particles;

    void Start()
    {
        gas = GetComponent<ParticleSystem>();

        var main = gas.main;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.scalingMode = ParticleSystemScalingMode.Local;

        particles = new ParticleSystem.Particle[main.maxParticles];

        if (playerHealth != null)
        {
            playerCollider =
                playerHealth.GetComponent<BoxCollider>();
        }
    }

    void LateUpdate()
    {
        touchingGas = false;
        closestDistance = -1f;

        activeParticles = gas.GetParticles(particles);

        if (playerHealth == null ||
            playerCollider == null ||
            playerHealth.isDefeated)
            return;

        for (int i = 0; i < activeParticles; i++)
        {
            // Convert local particle position to world position
            Vector3 position = transform.position +
                transform.rotation * Vector3.Scale(
                    particles[i].position,
                    transform.localScale
                );

            Vector3 closest =
                playerCollider.ClosestPoint(position);

            float distance =
                Vector3.Distance(position, closest);

            if (closestDistance < 0 ||
                distance < closestDistance)
            {
                closestDistance = distance;
            }

            if (distance <= hitRadius)
            {
                touchingGas = true;
            }
        }

        if (touchingGas)
        {
            playerHealth.TakeDamage(
                damagePerSecond * Time.deltaTime
            );
        }
    }
}