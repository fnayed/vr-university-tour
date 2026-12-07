using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.UI;

// Візуальний та звуковий фідбек кнопки: збільшення при наведенні променя,
// "натискання" при кліку, звуки hover/click та вібрація контролера.
public class UIButtonFeedback : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip hoverClip;
    [SerializeField] AudioClip clickClip;
    [SerializeField] float hoverScale = 1.08f;
    [SerializeField] float pressScale = 0.95f;

    Vector3 baseScale;
    float target = 1f;

    void Awake() => baseScale = transform.localScale;

    void OnDisable()
    {
        target = 1f;
        transform.localScale = baseScale;
    }

    void Update()
    {
        transform.localScale = Vector3.Lerp(transform.localScale, baseScale * target, Time.unscaledDeltaTime * 15f);
    }

    public void OnPointerEnter(PointerEventData e)
    {
        target = hoverScale;
        if (audioSource && hoverClip) audioSource.PlayOneShot(hoverClip, 0.5f);
        Haptic(e, 0.15f, 0.05f);
    }

    public void OnPointerExit(PointerEventData e) => target = 1f;

    public void OnPointerDown(PointerEventData e)
    {
        target = pressScale;
        if (audioSource && clickClip) audioSource.PlayOneShot(clickClip);
        Haptic(e, 0.5f, 0.1f);
    }

    public void OnPointerUp(PointerEventData e) => target = hoverScale;

    static void Haptic(PointerEventData e, float amplitude, float duration)
    {
        if (e is TrackedDeviceEventData td && td.interactor is XRBaseInputInteractor input)
            input.SendHapticImpulse(amplitude, duration);
    }
}
