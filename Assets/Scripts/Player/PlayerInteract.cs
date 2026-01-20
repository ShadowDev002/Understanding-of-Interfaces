using Unity.Mathematics;
using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    [SerializeField] private Transform _cameraTransform;
    [SerializeField] private float _interactionRange = 3f;
    [SerializeField] private LayerMask _interactionLayers;
    [SerializeField] private InputHandler _inputHandler;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _inputHandler = GetComponent<InputHandler>();
        _inputHandler.OnInteract += HandleInteractInput;
    }
    private void OnDestroy()
    {
        _inputHandler.OnInteract -= HandleInteractInput;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
    private void HandleInteractInput()
    {
        Ray ray = new Ray(_cameraTransform.position, _cameraTransform.forward);
        RaycastHit hit;

        Debug.DrawRay(ray.origin, ray.direction * _interactionRange, Color.red, 1f);
        if (Physics.Raycast(ray, out hit, _interactionRange, _interactionLayers))
        {
            //check if the hit object has an IInteractable component
            if (hit.collider.TryGetComponent(out IInteractable interactable))
            {
                interactable.Interact();
                Debug.Log("Interacted with " + hit.collider.name);
            }
        }
    }
}
