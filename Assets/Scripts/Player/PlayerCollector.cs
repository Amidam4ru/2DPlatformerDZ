using UnityEngine;

public class PlayerCollector : MonoBehaviour
{
    [SerializeField] private Player _player;

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.TryGetComponent<ICollectable>(out var collectable))
        {
            collectable.Collect(_player);
        }
    }
}
