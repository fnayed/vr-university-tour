using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// Об'єкт, який активується променем контролера: при наведенні підсвічується,
// при натисканні (Select) програє звук і викликає onActivated.
[RequireComponent(typeof(XRSimpleInteractable))]
public class RayActivatable : MonoBehaviour
{
    [SerializeField] Color highlightColor = new Color(0.1f, 0.6f, 1f);
    [SerializeField] float highlightIntensity = 0.6f;
    [SerializeField] AudioSource activationAudio;
    [SerializeField] AudioClip activationClip;
    [SerializeField] UnityEvent onActivated = new UnityEvent();

    Material[] materials;
    Color[] baseEmission;

    void Awake()
    {
        var interactable = GetComponent<XRSimpleInteractable>();
        interactable.hoverEntered.AddListener(_ => SetHighlight(true));
        interactable.hoverExited.AddListener(_ => SetHighlight(false));
        interactable.selectEntered.AddListener(OnSelected);

        // Власні копії матеріалів, щоб підсвічування не змінювало спільні матеріали сцени
        var list = new System.Collections.Generic.List<Material>();
        foreach (var r in GetComponentsInChildren<Renderer>())
            list.AddRange(r.materials);
        materials = list.ToArray();
        baseEmission = new Color[materials.Length];
        for (int i = 0; i < materials.Length; i++)
        {
            materials[i].EnableKeyword("_EMISSION");
            baseEmission[i] = materials[i].HasProperty("_EmissionColor") ? materials[i].GetColor("_EmissionColor") : Color.black;
        }
    }

    void OnSelected(SelectEnterEventArgs args)
    {
        if (activationAudio != null && activationClip != null)
            activationAudio.PlayOneShot(activationClip);
        onActivated.Invoke();
    }

    void SetHighlight(bool on)
    {
        for (int i = 0; i < materials.Length; i++)
            if (materials[i].HasProperty("_EmissionColor"))
                materials[i].SetColor("_EmissionColor", on ? baseEmission[i] + highlightColor * highlightIntensity : baseEmission[i]);
    }
}
