using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PlayerInputReader))]
public class PlayerMover : MonoBehaviour
{
    [SerializeField] private float _speed = 10;
    [SerializeField] private GroundDetector _groundDetector;
    [SerializeField] private float _jumpForce = 7f;

    private Rigidbody2D _rigidbody;
    private PlayerInputReader _inputReader;
    private Vector2 _direction;

    public bool IsGround => _groundDetector.IsGround;
    public float VelocityY => _rigidbody.linearVelocityY;
    public float VelocityX => _rigidbody.linearVelocityX;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _inputReader = GetComponent<PlayerInputReader>();
        _direction  = new Vector2(_rigidbody.linearVelocity.x, _rigidbody.linearVelocity.y);
    }

    private void OnEnable()
    {
        _inputReader.Moved += SetDirection;
        _inputReader.Jumped += Jump; 
    }

    private void OnDisable()
    {
        _inputReader.Moved -= SetDirection;
        _inputReader.Jumped -= Jump;
    }

    private void FixedUpdate()
    {
        _rigidbody.linearVelocity = new Vector2(_direction.x, _rigidbody.linearVelocity.y);
    }

    private void SetDirection(float direction)
    {
        _direction.x = direction * _speed;
    }

    private void Jump()
    {
        if (_groundDetector.IsGround == true)
        {
            Vector2 velocity = _rigidbody.linearVelocity;
            velocity.y = _jumpForce;
            _rigidbody.linearVelocity = velocity;
        }
    }
}
