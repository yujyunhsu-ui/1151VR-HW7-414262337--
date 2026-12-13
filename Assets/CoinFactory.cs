using UnityEngine;

public class CoinFactory : MonoBehaviour
{
    public GameObject goldPrefab;
    public GameObject silverPrefab;
    public GameObject copperPrefab;

    [Header("可調整參數")]
    public float interval = 1.0f;   // 產生間隔（秒）
    public float speed = 3.0f;      // 掉落速度
    [Range(0f, 1f)] public float goldRate = 0.2f;   // 金幣機率 20%
    [Range(0f, 1f)] public float silverRate = 0.3f; // 銀幣機率 30%（剩下為銅幣）

    private float timer = 0f;

    void Update()
    {
        if (GameDirector.Instance != null && GameDirector.Instance.isGameOver) return;

        timer += Time.deltaTime;
        if (timer >= interval)
        {
            timer = 0f;
            SpawnCoin();
        }
    }

    void SpawnCoin()
    {
        float r = Random.value;
        GameObject prefabToSpawn;

        if (r < goldRate) prefabToSpawn = goldPrefab;
        else if (r < goldRate + silverRate) prefabToSpawn = silverPrefab;
        else prefabToSpawn = copperPrefab;

        // 畫面上方由左至右隨機位置產生
        Vector3 spawnPos = new Vector3(Random.Range(-6f, 6f), 6f, 0f);
        GameObject coinObj = Instantiate(prefabToSpawn, spawnPos, Quaternion.Euler(90, 0, 0));

        // 套用 Factory 設定的速度
        Coin coin = coinObj.GetComponent<Coin>();
        if (coin != null) coin.speed = speed;
    }
}