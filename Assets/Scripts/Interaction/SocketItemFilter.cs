using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Filtering;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

// Фільтр сокета: підходящий предмет (з потрібним SocketItem) фіксується,
// будь-який інший сокет ігнорує — не підсвічує і не захоплює.
public class SocketItemFilter : MonoBehaviour, IXRHoverFilter, IXRSelectFilter
{
    [SerializeField] string acceptedItemId = "cup";

    public bool canProcess => isActiveAndEnabled;

    public bool Process(IXRHoverInteractor interactor, IXRHoverInteractable interactable) => IsAccepted(interactable.transform);

    public bool Process(IXRSelectInteractor interactor, IXRSelectInteractable interactable) => IsAccepted(interactable.transform);

    bool IsAccepted(Transform item)
    {
        return item.TryGetComponent(out SocketItem socketItem) && socketItem.ItemId == acceptedItemId;
    }
}
