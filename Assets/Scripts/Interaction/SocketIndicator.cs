using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

// Індикатор сокета: червоне кільце — порожньо, жовте — підходящий предмет поруч, зелене — предмет встановлено.
[RequireComponent(typeof(XRSocketInteractor))]
public class SocketIndicator : MonoBehaviour
{
    [SerializeField] Renderer ring;
    [SerializeField] AudioSource snapSound;
    [SerializeField] Color emptyColor = new Color(0.9f, 0.15f, 0.1f);
    [SerializeField] Color hoverColor = new Color(1f, 0.8f, 0.1f);
    [SerializeField] Color filledColor = new Color(0.1f, 0.9f, 0.3f);

    XRSocketInteractor socket;
    Material ringMaterial;

    void Awake()
    {
        socket = GetComponent<XRSocketInteractor>();
        ringMaterial = ring.material;
        ringMaterial.EnableKeyword("_EMISSION");
        socket.hoverEntered.AddListener(_ => { if (!socket.hasSelection) SetColor(hoverColor); });
        socket.hoverExited.AddListener(_ => SetColor(socket.hasSelection ? filledColor : emptyColor));
        socket.selectEntered.AddListener(_ => OnPlaced());
        socket.selectExited.AddListener(_ => SetColor(emptyColor));
        SetColor(emptyColor);
    }

    void OnPlaced()
    {
        SetColor(filledColor);
        if (snapSound != null)
            snapSound.Play();
    }

    void SetColor(Color c)
    {
        ringMaterial.color = c * 0.6f;
        ringMaterial.SetColor("_EmissionColor", c * 1.5f);
    }
}
