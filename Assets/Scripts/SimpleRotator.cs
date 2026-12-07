using UnityEngine;

// Повільно обертає об'єкт (глобус) — динамічний об'єкт для перевірки Light Probes.
public class SimpleRotator : MonoBehaviour
{
    [SerializeField] float degreesPerSecond = 30f;

    void Update()
    {
        transform.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f, Space.World);
    }
}
