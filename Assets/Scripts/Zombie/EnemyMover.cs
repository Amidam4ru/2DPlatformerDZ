using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyMover : MonoBehaviour
{
    [SerializeField] private Transform[] _wayPoints;
    [SerializeField] private float _speed;
    [SerializeField] private float _inaccuracy = 0.5f;

    private Transform _target;
    private Transform _activeWayPoint;
    private int _activeWayPointId;
    private Rigidbody2D _rigidBody;
    private bool _isPlayerDetected;
    private bool _isMoveRight;
    private Vector3 _originalScale;

    private void Awake()
    {
        _rigidBody = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        if (_wayPoints.Length == 0)
        {
            _activeWayPoint = transform;
        }
        else
        {
            _activeWayPointId = 0;
            _activeWayPoint = _wayPoints[_activeWayPointId];
        }

        _target = _activeWayPoint;
        _isPlayerDetected = false;
        _isMoveRight = true;
        _originalScale = transform.localScale;
    }

    private void FixedUpdate()
    {
        float directionX = Mathf.Sign(_target.position.x - transform.position.x);

        _rigidBody.linearVelocity = new Vector2(directionX* _speed, _rigidBody.linearVelocity.y);
    }

    private void Update()
    {
        if (Vector2.Distance(transform.position, _target.position) <= _inaccuracy && _isPlayerDetected == false)
        {
            SwitchWayPoint();
        }

        if (_isMoveRight != _rigidBody.linearVelocity.x > 0)
        {
            _isMoveRight = !_isMoveRight;
            Flip(Mathf.Sign(_rigidBody.linearVelocity.x));
        }
    }

    private void SwitchWayPoint()
    {
        _activeWayPointId ++;

        if (_activeWayPointId == _wayPoints.Length)
        {
            _activeWayPointId = 0;
        }

        _activeWayPoint = _wayPoints[_activeWayPointId];

        _target = _activeWayPoint;
    }

    private void Flip(float direction)
    {
        float sign = Mathf.Sign(direction);

        transform.localScale = new Vector3(_originalScale.x * sign, _originalScale.y, _originalScale.z);
    }
}
