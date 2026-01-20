using UnityEngine;

public interface IInteractable
{
    //whoever implements it, must define this method
    void Interact();
    string InteractionPrompt { get;  }
}
