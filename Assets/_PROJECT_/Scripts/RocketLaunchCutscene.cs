using UnityEngine;
using UnityEngine.SceneManagement;

public class RocketLaunchCutscene : MonoBehaviour
{
    // Fields

    [SerializeField] private string _nextSceneName = "Level 6 - Spaceship";

    private bool _isLoadingScene;

    // Public Methods

    public void LoadNextScene()
    {
        if (_isLoadingScene)
        {
            return;
        }

        _isLoadingScene = true;

        Debug.Log("Loading next scene: " + _nextSceneName);

        SceneManager.LoadScene(_nextSceneName);
    }
}