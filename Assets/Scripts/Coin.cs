using UnityEngine;

public class Coin : MonoBehaviour, ICollectable
{
    [SerializeField] private int _number = 1;

    private bool _isCollected;

    private void Awake()
    {
        _isCollected = false;
    }

    public void Collect(Player player)
    {
        if (_isCollected)
            return;

        _isCollected = true;

        if (player.TryGetComponent(out CoinsCollector coinsCollector))
        {
            coinsCollector.Add(_number);
        }

        Destroy(gameObject);
    }
}
