using UnityEngine;

[RequireComponent(typeof(Animator))]
public class PlayerAnimationController : MonoBehaviour
{
    [SerializeField] private PlayerMover _playerMover;
    [SerializeField] private PlayerInputReader _inputReader;

    private Animator _animator;
    private Vector3 _originalLocalScale;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _originalLocalScale = transform.localScale;
    }

    private void OnEnable()
    {
        _inputReader.Moved += Flip;
    }

    private void OnDisable()
    {
        _inputReader.Moved -= Flip;
    }

    private void Update()
    {
        SetRunning();
        MoveInAir();
    }

    private void SetRunning()
    {
        bool isRunning = _playerMover.VelocityX != 0 && _playerMover.IsGround;

        _animator.SetBool(PlayerAnimatorParams.IsRunning, isRunning);
    }

    private void Flip(float direction)
    {
        if (direction != 0)
        {
            float sign = Mathf.Sign(direction);

            transform.localScale = new Vector3(_originalLocalScale.x * sign, _originalLocalScale.y, _originalLocalScale.z);
        }
    }

    private void MoveInAir()
    {
        float verticalVelocity = _playerMover.VelocityY;

        _animator.SetBool(PlayerAnimatorParams.IsGround, _playerMover.IsGround);
        _animator.SetFloat(PlayerAnimatorParams.VerticalVelocity, verticalVelocity);
    }
}
