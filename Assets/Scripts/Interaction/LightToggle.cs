using UnityEngine;

// Вмикач світла: вмикає/вимикає групу ламп разом з емісивними плафонами.
public class LightToggle : MonoBehaviour
{
    [SerializeField] Light[] lights;
    [SerializeField] Renderer[] emissiveRenderers;

    bool isOn = true;
    Color[] baseEmission;

    void Start()
    {
        baseEmission = new Color[emissiveRenderers.Length];
        for (int i = 0; i < emissiveRenderers.Length; i++)
            baseEmission[i] = emissiveRenderers[i].material.GetColor("_EmissionColor");
    }

    public void Toggle()
    {
        isOn = !isOn;
        foreach (var l in lights)
            l.enabled = isOn;
        for (int i = 0; i < emissiveRenderers.Length; i++)
            emissiveRenderers[i].material.SetColor("_EmissionColor", isOn ? baseEmission[i] : Color.black);
    }
}
