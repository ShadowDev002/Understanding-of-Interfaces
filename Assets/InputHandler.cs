using System;
using UnityEngine;

public class InputHandler : MonoBehaviour
{
    [Header("Continous character input values")]
    public Vector2 Move;
    public Vector2 Look;
    public bool Sprint;

    [Header("Input system script")]
    private InputSystem_Actions _inputActions;

    //One time actions
    public event Action OnJump;
    public event Action OnInteract;

    private void Awake()
    {
        _inputActions = new InputSystem_Actions();
    }
    private void OnEnable()
    {
        _inputActions.Player.Enable();
        //pooling for continous events
        _inputActions.Player.Move.performed += ctx => Move = ctx.ReadValue<Vector2>();
        _inputActions.Player.Move.canceled += ctx => Move = Vector2.zero;
        
        _inputActions.Player.Look.performed += ctx => Look = ctx.ReadValue<Vector2>();
        _inputActions.Player.Look.canceled += ctx => Look = Vector2.zero;
        
        _inputActions.Player.Sprint.performed += ctx => Sprint = true;
        _inputActions.Player.Sprint.canceled += ctx => Sprint = false;
        
        //event triggers for one time events
        _inputActions.Player.Jump.performed += ctx => OnJump?.Invoke();
        _inputActions.Player.Interact.performed += ctx => OnInteract?.Invoke();
    }
    private void OnDisable()
    {
        _inputActions.Player.Disable();
    }
}
