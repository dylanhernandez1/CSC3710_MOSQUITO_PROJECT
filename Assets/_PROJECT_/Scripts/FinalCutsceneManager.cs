using UnityEngine;

public class FinalCutsceneManager : MonoBehaviour
{
    // Fields

    [Header("Cutscene Objects")]
    [SerializeField] private GameObject _rocket;
    [SerializeField] private GameObject _theEndScreen;

    // Monobehaviour Methods (Awake, Start, Update, ...)
    public bool ovverideShowSkeetEscape = false;
    public GameObject skeetEscapeShuttle;

    private void Start()
    {
        if (PlayerPrefs.GetInt("Escaped") == 1 || ovverideShowSkeetEscape)
        {
            skeetEscapeShuttle.SetActive(true);
        }

        if (_theEndScreen != null)
        {
            _theEndScreen.SetActive(false);
        }
    }

    // Public Methods

    public void DeleteRocket()
    {
        if (_rocket != null)
        {
            Destroy(_rocket);
        }
    }

    public void ShowTheEndScreen()
    {
        if (_theEndScreen != null)
        {
            _theEndScreen.SetActive(true);
        }
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}