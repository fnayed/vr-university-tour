using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Comfort;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Movement;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Turning;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

// Панель налаштувань комфорту: кут Snap Turn (30° / 45° / 90°),
// перемикання Snap / плавний поворот, віньєтка (Tunneling Vignette) та швидкість плавного руху.
public class ComfortSettings : MonoBehaviour
{
    [SerializeField] SnapTurnProvider snapTurn;
    [SerializeField] ContinuousMoveProvider move;
    [SerializeField] TunnelingVignetteController vignette;
    [SerializeField] ControllerInputActionManager[] controllers; // перемикають джойстик між Snap і Continuous Turn
    [SerializeField] TextMesh status;
    [SerializeField] Renderer[] angleButtons; // 30, 45, 90
    [SerializeField] Renderer smoothTurnButton;
    [SerializeField] float[] speeds = { 1f, 1.5f, 2.5f };

    int speedIndex = 1;
    bool vignetteOn = true;
    bool smoothOn;

    void Start()
    {
        SetAngle(snapTurn.turnAmount);
        Refresh();
    }

    public void Snap30() => SetAngle(30f);
    public void Snap45() => SetAngle(45f);
    public void Snap90() => SetAngle(90f);

    void SetAngle(float a)
    {
        snapTurn.turnAmount = a;
        if (smoothOn) ToggleSmoothTurn(); // вибір кута повертає режим Snap Turn
        float[] angles = { 30f, 45f, 90f };
        for (int i = 0; i < angleButtons.Length; i++)
            angleButtons[i].material.color = Mathf.Approximately(angles[i], a) ? new Color(0.2f, 0.8f, 0.3f) : new Color(0.25f, 0.3f, 0.4f);
        Refresh();
    }

    // Snap Turn (дискретний, за завданням) <-> плавний поворот (Continuous Turn Provider)
    public void ToggleSmoothTurn()
    {
        smoothOn = !smoothOn;
        foreach (var c in controllers) if (c != null) c.smoothTurnEnabled = smoothOn;
        if (smoothTurnButton != null)
            smoothTurnButton.material.color = smoothOn ? new Color(0.2f, 0.8f, 0.3f) : new Color(0.25f, 0.3f, 0.4f);
        Refresh();
    }

    public void ToggleVignette()
    {
        vignetteOn = !vignetteOn;
        foreach (var p in vignette.locomotionVignetteProviders) p.enabled = vignetteOn;
        Refresh();
    }

    public void CycleSpeed()
    {
        speedIndex = (speedIndex + 1) % speeds.Length;
        move.moveSpeed = speeds[speedIndex];
        Refresh();
    }

    void Refresh()
    {
        if (status == null) return;
        string turn = smoothOn ? "плавний" : $"Snap {snapTurn.turnAmount:0}°";
        status.text = $"Поворот: {turn}\nВіньєтка: {(vignetteOn ? "увімк." : "вимк.")}\nШвидкість: {move.moveSpeed:0.#} м/с";
    }
}
