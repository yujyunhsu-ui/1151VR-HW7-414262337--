using UnityEngine;

public class Coin : MonoBehaviour
{
    public int value = 1000;
    public float speed = 3f;

    void Update()
    {
        // 從上往下掉落
        transform.Translate(Vector3.down * speed * Time.deltaTime, Space.World);

        // 掉出畫面下方自動銷毀
        if (transform.position.y < -5f)
        {
            Destroy(gameObject);
        }
    }

    // 被角色接住觸發加分並銷毀
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameDirector.Instance.AddMoney(value);
            Destroy(gameObject);
        }
    }
}