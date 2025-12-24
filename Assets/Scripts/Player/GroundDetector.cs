using UnityEngine;

public class GroundDetector : MonoBehaviour
{
    [SerializeField] private Vector2 _boxSize = new Vector2(0.7f, 0.2f);

    private bool _isOnGround;

    public bool IsGround => _isOnGround;

    private void Start()
    {
        _isOnGround = false;
    }

    private void FixedUpdate()
    {
        Collider2D[] hits = Physics2D.OverlapBoxAll(transform.position, _boxSize, 0f);

        foreach (Collider2D hit in hits)
        {
            if (hit != null && hit.gameObject.TryGetComponent(out Platform platform))
            {
                _isOnGround = true;

                break;
            }
            else
            {
                _isOnGround = false;
            }
        }
    }
}
