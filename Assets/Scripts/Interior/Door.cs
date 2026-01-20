using UnityEngine;

public class Door : MonoBehaviour, IInteractable
{
    private bool _isOpen = false;
    public string InteractionPrompt => _isOpen ? "Close Door" : "Open Door";

    public void Interact()
    {
        _isOpen = !_isOpen;
        transform.Rotate(0f, _isOpen ? 90f : -90f, 0f);
        Debug.Log("Door rotated");
    }
}
