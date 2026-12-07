using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

// Візуальний індикатор валідної зони телепортації:
// зона напівпрозора, при наведенні променя телепорту — яскраво світиться.
[RequireComponent(typeof(BaseTeleportationInteractable))]
public class TeleportZoneHighlight : MonoBehaviour
{
    [SerializeField] Color idleColor = new Color(0.1f, 0.8f, 1f, 0.18f);
    [SerializeField] Color hoverColor = new Color(0.2f, 1f, 0.5f, 0.45f);
    Material mat;

    void Awake()
    {
        mat = GetComponent<Renderer>().material;
        var t = GetComponent<BaseTeleportationInteractable>();
        t.hoverEntered.AddListener(_ => Set(hoverColor, 1.2f));
        t.hoverExited.AddListener(_ => Set(idleColor, 0.3f));
        Set(idleColor, 0.3f);
    }

    void Set(Color c, float glow)
    {
        mat.color = c;
        mat.SetColor("_EmissionColor", new Color(c.r, c.g, c.b) * glow);
    }
}
