using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
public class TPSController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CharacterController _characterController;
    [SerializeField] private Transform _cameraTransform;
    [SerializeField] private InputHandler _inputHandler;
    
    [Header("Movement Settings")]
    [SerializeField] private float _walkspeed = 3f;
    [SerializeField] private float _runspeed = 3f;
    [SerializeField] private float _rotationSmothTime = 0.1f;
    //[SerializeField] private float _speedChangeRate = 10f;
    [SerializeField] private float _jumpHeight = 1.6f;
    [SerializeField] private float _gravity = -17f;

    [Header("Ground Check")]
    [SerializeField] private Transform _groundCheck;
    [SerializeField] private float _groundedRadius = 0.28f;
    [SerializeField] private LayerMask _groundLayers;

    [Header("Variables")]
    public bool _isGrounded;
    public float _verticalVelocity;
    private float _rotationVelocity;

    private void Awake()
    {
        if (Camera.main != null)
        {
            _cameraTransform = Camera.main.transform;
        } else
        {
            Debug.Log("No main camera found in scene");
        }
    }
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        _inputHandler = GetComponent<InputHandler>();
        _inputHandler.OnJump += HandleJumpInput;
        _characterController = GetComponent<CharacterController>();
        if(_characterController == null)
        {
            Debug.LogError("CharacterController component not found");
        }
    }
    private void OnDestroy()
    {
        if(_inputHandler != null)
        {
            _inputHandler.OnJump -= HandleJumpInput;
        }
    }
    //runs every frame
    void Update()
    {
        HandleGravity();
        HandleMovement();
    }
    //runs when pressing jump button(spacee)
    private void HandleJumpInput()
    {
        if(!_isGrounded) return;
        Jump();
    }

    private void Jump()
    {
        //calculate the jump velocity
        _verticalVelocity = Mathf.Sqrt(_jumpHeight * -2f * _gravity);    
    }
    private void HandleGravity()
    {
        _isGrounded = Physics.CheckSphere(_groundCheck.position, _groundedRadius, _groundLayers);
        if (_isGrounded && _verticalVelocity < 0.0f)
        {
            _verticalVelocity = -2f; //small negative value to keep the player grounded
        }
        //applying the jump "force" and the vertical movement to the _verticalVelocity
        _verticalVelocity += _gravity * Time.deltaTime;
    }
    private void HandleMovement()
    {
        if(_inputHandler == null) return;
        Vector2 input = _inputHandler.Move.magnitude > 0.1f ? _inputHandler.Move: Vector2.zero;
        float targetSpeed = _inputHandler.Sprint ? _runspeed : _walkspeed;
        Vector3 targetDirection = CalculateTargetDirection(input);
        Vector3 finalMovement = targetDirection.normalized * targetSpeed * Time.deltaTime + new Vector3(0.0f, _verticalVelocity, 0.0f) * Time.deltaTime;

        _characterController.Move(finalMovement);
    }

    private Vector3 CalculateTargetDirection(Vector2 input)
    {
        if(input.magnitude < 0.1f) return Vector3.zero;
        float tragetAngle = Mathf.Atan2(input.x, input.y) * Mathf.Rad2Deg + _cameraTransform.eulerAngles.y;
        float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, tragetAngle, ref _rotationVelocity, _rotationSmothTime);
        transform.rotation = Quaternion.Euler(0f, angle, 0f);

        return Quaternion.Euler(0f, tragetAngle, 0f) * Vector3.forward;
    }
    private void OnDrawGizmosSelected()
    {
        if (_groundCheck != null)
        {
            Gizmos.color = _isGrounded ? Color.green : Color.red;
            Gizmos.DrawSphere(_groundCheck.position, _groundedRadius);
        }
    }
}
