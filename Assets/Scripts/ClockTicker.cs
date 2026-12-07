using UnityEngine;

// Відтворює короткий звук цокання годинника щосекунди (PlayOneShot з 3D AudioSource).
[RequireComponent(typeof(AudioSource))]
public class ClockTicker : MonoBehaviour
{
    [SerializeField] float interval = 1f;
    AudioSource source;
    float timer;
    bool tock;

    void Start() => source = GetComponent<AudioSource>();

    void Update()
    {
        timer += Time.deltaTime;
        if (timer < interval) return;
        timer -= interval;
        tock = !tock;
        source.pitch = tock ? 0.85f : 1f; // "тік-так"
        source.PlayOneShot(source.clip);
    }
}
