using UnityEngine;

public class CoinsCollector : MonoBehaviour
{
    private int _number;

    private void Awake()
    {
        _number = 0;
    }

    public void Add(int number)
    {
        _number += number;
        Debug.Log(_number);
    }
}
