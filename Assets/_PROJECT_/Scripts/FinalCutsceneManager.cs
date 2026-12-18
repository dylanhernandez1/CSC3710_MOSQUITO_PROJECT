using UnityEngine;

public class FinalCutsceneManager : MonoBehaviour
{
    // Fields

    [Header("Cutscene Objects")]
    [SerializeField] private GameObject _rocket;
    [SerializeField] private GameObject _theEndScreen;

    // Monobehaviour Methods (Awake, Start, Update, ...)

    private void Start()
    {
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
    }
}