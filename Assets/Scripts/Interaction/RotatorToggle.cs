using UnityEngine;

// Глобус: запускає і зупиняє обертання (анімація об'єкта).
public class RotatorToggle : MonoBehaviour
{
    [SerializeField] SimpleRotator rotator;

    public void Toggle()
    {
        rotator.enabled = !rotator.enabled;
    }
}
