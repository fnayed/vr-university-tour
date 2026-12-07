using UnityEngine;

// Перемикає колір об'єкта по колу (активується променем).
public class ColorChanger : MonoBehaviour
{
    [SerializeField] Renderer targetRenderer;
    [SerializeField] Color[] colors = { Color.white, new Color(0.9f, 0.3f, 0.2f), new Color(0.2f, 0.6f, 0.9f), new Color(0.3f, 0.8f, 0.4f) };

    int index;

    public void NextColor()
    {
        index = (index + 1) % colors.Length;
        targetRenderer.material.color = colors[index];
    }
}
