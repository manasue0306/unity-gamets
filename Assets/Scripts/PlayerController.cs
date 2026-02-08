using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("移動設定")]
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float moveRange = 8f;

    private float horizontalInput;

    void Update()
    {
        // 左右の入力を取得
        horizontalInput = Input.GetAxis("Horizontal");

        // プレイヤーを左右に移動
        float newX = transform.position.x + horizontalInput * moveSpeed * Time.deltaTime;
        newX = Mathf.Clamp(newX, -moveRange, moveRange);

        transform.position = new Vector3(newX, transform.position.y, transform.position.z);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Obstacle"))
        {
            // 障害物に当たったらゲームオーバー
            GameManager.Instance.GameOver();
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Collectible"))
        {
            // 宝石を取得したらスコア加算
            GameManager.Instance.AddScore(10);
            Destroy(other.gameObject);
        }
    }
}
