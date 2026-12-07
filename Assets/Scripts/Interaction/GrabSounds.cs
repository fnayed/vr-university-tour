using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// Звуки предмета, який можна взяти: захоплення рукою і удар при падінні.
[RequireComponent(typeof(XRGrabInteractable), typeof(AudioSource))]
public class GrabSounds : MonoBehaviour
{
    [SerializeField] AudioClip grabClip;
    [SerializeField] AudioClip impactClip;
    [SerializeField] float minImpactSpeed = 1.2f;

    AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        GetComponent<XRGrabInteractable>().selectEntered.AddListener(_ => audioSource.PlayOneShot(grabClip));
    }

    void OnCollisionEnter(Collision collision)
    {
        float speed = collision.relativeVelocity.magnitude;
        if (impactClip != null && speed >= minImpactSpeed)
            audioSource.PlayOneShot(impactClip, Mathf.Clamp01(speed / 6f));
    }
}
