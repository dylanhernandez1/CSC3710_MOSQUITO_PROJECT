using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System;

// Not following conventions here , really squeezed on time so its not pretty
public class SelfDestructManager : MonoBehaviour
{
    public static SelfDestructManager Instance;

    [Header("Self Destruct")]
    bool selfDestructPressed = false;
    public float selfDestructTime = 20f;
    public float selfDestructTimer = float.PositiveInfinity;
    public GameObject selfDestructTimerCanvas;
    public TMP_Text selfDestructTimerText;


    [Header("Escape Pod Vent Stuff")]
    public GameObject escapePodVentTrigger;
    public GameObject escapePodVentOpen;
    public GameObject escapePodVentClosed;

    void Awake()
    {
        if (Instance)
            DestroyImmediate(this);
        else
            Instance =this;
    }

    void Update()
    {
        if (!selfDestructPressed)
            return;

        if (selfDestructTimer > 0)
        {
            selfDestructTimer -= Time.deltaTime;

            selfDestructTimerText.text = $"Get Out! Ship self destructing in {Mathf.Round(selfDestructTimer * 100) / (float) 100}";
        }
        else
        {
            // Did not escape
            OnSelfDestruct();
        }
    }

    public void OnSelfDestructPressed()
    {
        selfDestructTimer = selfDestructTime;

        selfDestructTimerCanvas.SetActive(true);

        escapePodVentClosed.SetActive(false);
        escapePodVentOpen.SetActive(true);
        escapePodVentTrigger.SetActive(true);

        selfDestructPressed = true;
    }

    public void OnSelfDestruct(bool escapedInPods = false)
    {
        PlayerPrefs.SetInt("Escaped", escapedInPods ? 1 : 0);

        SceneManager.LoadScene("FinalCutscene", LoadSceneMode.Single);
    }
}
