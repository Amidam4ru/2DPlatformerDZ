using UnityEngine;

public class Coin : MonoBehaviour
{ 
    [SerializeField] private int _number = 1;

    private bool _isCollected;

    public int Number => _number;

    private void Awake()
    {
        _isCollected = false;
    }

    public void Collect()
    {
        if (_isCollected)
            return;

        _isCollected = true;

        Destroy(gameObject);
    }
}
