using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class PlayerInputReader : MonoBehaviour
{
    private PlayerInput _inputActions;

    public event UnityAction<float> Moved;
    public event UnityAction Jumped;

    private void Awake()
    {
        _inputActions = new PlayerInput();
    }

    private void OnEnable()
    {
        _inputActions.Mover.Enable();

        _inputActions.Mover.Move.performed += OnMove;
        _inputActions.Mover.Move.canceled += OnMove;

        _inputActions.Mover.Jump.performed += OnJump;
    }

    private void OnDisable()
    {
        _inputActions.Mover.Move.performed -= OnMove;
        _inputActions.Mover.Move.canceled -= OnMove;

        _inputActions.Mover.Jump.performed -= OnJump;

        _inputActions.Mover.Disable();
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        Moved?.Invoke(context.ReadValue<float>());
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        Jumped?.Invoke();
    }
}
