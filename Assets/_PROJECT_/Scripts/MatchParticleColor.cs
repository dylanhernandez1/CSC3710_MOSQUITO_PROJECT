using UnityEngine;

public class MatchParticleColor : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private ParticleSystem particleEffect;

    private void Start()
    {
        var main = particleEffect.main;
        main.startColor = spriteRenderer.color;
    }
}