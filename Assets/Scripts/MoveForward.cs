using UnityEngine;

public class MoveForward : MonoBehaviour
{
    [Header("移動設定")]
    [SerializeField] private float speed = 10f;
    [SerializeField] private float destroyZ = -10f;

    void Update()
    {
        // オブジェクトを手前に移動
        transform.Translate(Vector3.back * speed * Time.deltaTime);

        // 画面外に出たら削除
        if (transform.position.z < destroyZ)
        {
            Destroy(gameObject);
        }
    }
}
