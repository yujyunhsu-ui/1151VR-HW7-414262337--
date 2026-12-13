using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 8f;

    void Update()
    {
        // 用左右方向鍵或 A/D 鍵移動
        float move = Input.GetAxis("Horizontal") * moveSpeed * Time.deltaTime;
        transform.Translate(move, 0, 0);

        // 限制角色不要跑出畫面
        float clampedX = Mathf.Clamp(transform.position.x, -7f, 7f);
        transform.position = new Vector3(clampedX, transform.position.y, 0);
    }
}