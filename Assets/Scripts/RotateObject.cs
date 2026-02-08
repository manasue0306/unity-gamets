using UnityEngine;

public class RotateObject : MonoBehaviour
{
    [Header("回転設定")]
    [SerializeField] private float rotationSpeed = 100f;

    void Update()
    {
        // Y軸を中心に回転
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
    }
}
