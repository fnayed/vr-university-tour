using UnityEngine;

// Мітка предмета для сокета: сокет приймає тільки предмети з відповідним ідентифікатором.
public class SocketItem : MonoBehaviour
{
    [SerializeField] string itemId = "cup";

    public string ItemId => itemId;
}
