using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private GameObject _hint1;
    [SerializeField] private float _hint1Time;
    [SerializeField] private float _fadeTime;

    [SerializeField] private UnityEvent _huangsModeCall;

    private float _bootTime;
    void Awake()
    {
        // Singleton setup
        if (Instance)
            DestroyImmediate(this.gameObject);
        else
        {
            Instance = this;
            DontDestroyOnLoad(this);
        }

        _bootTime = Time.time;
    }

    private void Update()
    {
        if (_hint1 != null)
        {
            float curTime = Time.time - _bootTime;
            if (curTime > _hint1Time && curTime < _hint1Time+_fadeTime)
            {
                _hint1.SetActive(true);
            } else
            {
                _hint1.SetActive(false);
            }
        }

        if (Keyboard.current.hKey.wasPressedThisFrame)
        {
            if (_huangsModeCall != null)
            {
                _huangsModeCall?.Invoke();
            } else
            {
                Debug.Log("HuangsMode is not set in the inspector for game manager!!");
            }
        }
    }

    /// <summary>
    /// Run to load the game from the first level
    /// </summary>
    public void OnPlayButtonPressed() => SwitchScenes("Level 1");

    /// <summary>
    /// Abstraction for loading levels
    /// </summary>
    public void SwitchScenes(string sceneName)
    {
        SceneManager.LoadScene(sceneName, LoadSceneMode.Single);

        Debug.Log("Loading scene: " + sceneName);
    }
}
