using System.Collections;
using UnityEngine;

// Логіка відкриття/закриття інформаційної панелі (з анімацією масштабу та звуком).
public class InfoPanelToggle : MonoBehaviour
{
    [SerializeField] Transform panel;
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip openClip;
    [SerializeField] AudioClip closeClip;
    [SerializeField] float animTime = 0.25f;

    Vector3 shownScale;
    Coroutine anim;

    void Awake()
    {
        shownScale = panel.localScale;
        panel.gameObject.SetActive(false);
    }

    public bool IsOpen => panel.gameObject.activeSelf;

    public void Toggle()
    {
        if (IsOpen) Close(); else Open();
    }

    public void Open()
    {
        if (IsOpen) return;
        panel.gameObject.SetActive(true);
        if (audioSource && openClip) audioSource.PlayOneShot(openClip);
        Animate(0.01f, 1f, false);
    }

    public void Close()
    {
        if (!IsOpen) return;
        if (audioSource && closeClip) audioSource.PlayOneShot(closeClip);
        Animate(1f, 0.01f, true);
    }

    void Animate(float from, float to, bool hideAtEnd)
    {
        if (anim != null) StopCoroutine(anim);
        anim = StartCoroutine(Run(from, to, hideAtEnd));
    }

    IEnumerator Run(float from, float to, bool hideAtEnd)
    {
        for (float t = 0; t < animTime; t += Time.deltaTime)
        {
            float k = Mathf.SmoothStep(0, 1, t / animTime);
            panel.localScale = shownScale * Mathf.Lerp(from, to, k);
            yield return null;
        }
        panel.localScale = shownScale * to;
        if (hideAtEnd)
        {
            panel.gameObject.SetActive(false);
            panel.localScale = shownScale;
        }
    }
}
