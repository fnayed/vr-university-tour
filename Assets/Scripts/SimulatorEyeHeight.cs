using Unity.XR.CoreUtils;
using UnityEngine;

// Тільки для тестування в редакторі без шолома: XR Interaction Simulator ставить голову на висоту 0,
// тому при Tracking Origin = Floor камера опинилася б на підлозі. Скрипт висить на об'єкті симулятора
// з тегом EditorOnly, тож у збірку для Quest не потрапляє.
public class SimulatorEyeHeight : MonoBehaviour
{
    [SerializeField] XROrigin origin;
    [SerializeField] float eyeHeight = 1.4f;

    void Awake()
    {
        origin.RequestedTrackingOriginMode = XROrigin.TrackingOriginMode.Device;
        origin.CameraYOffset = eyeHeight;
    }
}
