using System.Collections;
using UnityEngine;

// Головне меню туру: "Почати" / "Інфо" / "Вихід".
// Поки меню відкрите, провайдери переміщення вимкнені — рухатися можна тільки після "Почати".
public class MainMenuController : MonoBehaviour
{
    [SerializeField] CanvasGroup menuGroup;
    [SerializeField] GameObject mainPage;
    [SerializeField] GameObject infoPage;
    [SerializeField] Behaviour[] locomotionProviders;
    [SerializeField] AudioSource uiAudio;
    [SerializeField] AudioClip openClip;
    [SerializeField] float fadeTime = 0.35f;

    Vector3 baseScale;

    void Awake()
    {
        baseScale = menuGroup.transform.localScale;
    }

    void Start()
    {
        SetLocomotionEnabled(false);
        ShowMainPage();
    }

    public void StartExperience()
    {
        SetLocomotionEnabled(true);
        StartCoroutine(FadeOut());
    }

    public void ShowInfo()
    {
        mainPage.SetActive(false);
        infoPage.SetActive(true);
        if (uiAudio != null && openClip != null)
            uiAudio.PlayOneShot(openClip);
    }

    public void ShowMainPage()
    {
        infoPage.SetActive(false);
        mainPage.SetActive(true);
    }

    public void ExitApp()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void SetLocomotionEnabled(bool enabledState)
    {
        foreach (var provider in locomotionProviders)
            if (provider != null)
                provider.enabled = enabledState;
    }

    IEnumerator FadeOut()
    {
        menuGroup.interactable = false;
        for (float t = 0; t < fadeTime; t += Time.deltaTime)
        {
            float k = t / fadeTime;
            menuGroup.alpha = 1f - k;
            menuGroup.transform.localScale = baseScale * Mathf.Lerp(1f, 0.9f, k);
            yield return null;
        }
        menuGroup.gameObject.SetActive(false);
    }
}
