using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// Головне меню туру: "Почати" / "Інфо" / "Вихід".
// Поки меню відкрите, провайдери переміщення вимкнені — рухатися можна тільки після "Почати".
// Кнопка меню на лівому контролері (☰) або кнопка "Меню" на стіні повертає меню перед користувачем.
public class MainMenuController : MonoBehaviour
{
    [SerializeField] CanvasGroup menuGroup;
    [SerializeField] GameObject mainPage;
    [SerializeField] GameObject infoPage;
    [SerializeField] Behaviour[] locomotionProviders;
    [SerializeField] Transform head;
    [SerializeField] float distanceFromHead = 1.6f;
    [SerializeField] string menuButtonBinding = "<XRController>{LeftHand}/menuButton";
    [SerializeField] AudioSource uiAudio;
    [SerializeField] AudioClip openClip;
    [SerializeField] float fadeTime = 0.35f;

    Vector3 baseScale;
    InputAction menuButton;

    void Awake()
    {
        baseScale = menuGroup.transform.localScale;
        menuButton = new InputAction("Open Menu", InputActionType.Button, menuButtonBinding);
        menuButton.performed += _ => OpenMenu();
    }

    void OnEnable() => menuButton.Enable();

    void OnDestroy() => menuButton.Dispose();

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

    public void OpenMenu()
    {
        if (menuGroup.gameObject.activeSelf)
            return;

        // Ставимо меню перед користувачем на рівні очей, де б він не стояв
        var forward = Vector3.ProjectOnPlane(head.forward, Vector3.up).normalized;
        menuGroup.transform.position = head.position + forward * distanceFromHead;
        menuGroup.transform.rotation = Quaternion.LookRotation(forward, Vector3.up);

        menuGroup.transform.localScale = baseScale;
        menuGroup.alpha = 1f;
        menuGroup.interactable = true;
        menuGroup.gameObject.SetActive(true);
        ShowMainPage();
        SetLocomotionEnabled(false);
        if (uiAudio != null && openClip != null)
            uiAudio.PlayOneShot(openClip);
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
