using UnityEngine;

// Колонка: вмикає і вимикає музику.
public class AudioToggle : MonoBehaviour
{
    [SerializeField] AudioSource source;

    public void Toggle()
    {
        if (source.isPlaying)
            source.Stop();
        else
            source.Play();
    }
}
