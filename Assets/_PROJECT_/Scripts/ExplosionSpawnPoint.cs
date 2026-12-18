using System.Collections;
using UnityEngine;

public class ExplosionSpawnPoint : MonoBehaviour
{
    // Fields

    [Header("Effect")]
    [SerializeField] private GameObject _explosionPrefab;
    [SerializeField] private float _effectLifetime = 5f;

    [Header("Spawn Settings")]
    [SerializeField] private int _spawnCount = 3;
    [SerializeField] private float _timeBetweenSpawns = 0.4f;
    [SerializeField]
    private Vector2 _randomStartDelayRange =
        new Vector2(0f, 0.4f);

    [SerializeField] private bool _playOnStart = true;

    private bool _hasPlayed;

    // Monobehaviour Methods (Awake, Start, Update, ...)

    private void Start()
    {
        if (_playOnStart)
        {
            PlayExplosions();
        }
    }

    // Public Methods

    public void PlayExplosions()
    {
        if (_hasPlayed)
        {
            return;
        }

        _hasPlayed = true;

        StartCoroutine(SpawnExplosionsRoutine());
    }

    // Private Methods

    private IEnumerator SpawnExplosionsRoutine()
    {
        float startDelay = Random.Range(
            _randomStartDelayRange.x,
            _randomStartDelayRange.y
        );

        yield return new WaitForSeconds(startDelay);

        for (int i = 0; i < _spawnCount; i++)
        {
            GameObject explosion = Instantiate(
                _explosionPrefab,
                transform.position,
                transform.rotation
            );

            Destroy(explosion, _effectLifetime);

            yield return new WaitForSeconds(
                _timeBetweenSpawns
            );
        }
    }
}