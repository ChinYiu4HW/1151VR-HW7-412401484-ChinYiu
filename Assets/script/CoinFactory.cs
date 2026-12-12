using UnityEngine;

public class CoinFactory : MonoBehaviour
{
    [Header("硬幣 Prefab")]
    public GameObject goldCoinPrefab;    // 1000 元
    public GameObject silverCoinPrefab;  // 100 元
    public GameObject bronzeCoinPrefab;  // 10 元

    [Header("生成參數（Interval / Speed / Rate）")]
    public float interval = 1.2f;      // 每隔幾秒產生一顆
    public float coinSpeed = 5.0f;     // 產出硬幣的掉落速度
    [Range(0f, 1f)]
    public float goldRate = 0.2f;      // 金幣機率
    [Range(0f, 1f)]
    public float silverRate = 0.35f;   // 銀幣機率

    [Header("生成位置範圍（配合前 +Z / 左 -X）")]
    public float spawnHeightY = 10.0f; // 空中掉落高度
    public float spawnRadius = 6.0f;   
    public Vector3 spawnCenter = Vector3.zero;

    private float delta = 0f;
    private GameDirector director;

    void Start()
    {
        GameObject dirObj = GameObject.Find("Director");
        if (dirObj != null)
        {
            director = dirObj.GetComponent<GameDirector>();
        }
    }

    void Update()
    {
        if (director != null && director.isGameOver) return;

        delta += Time.deltaTime;
        if (delta >= interval)
        {
            delta = 0f;
            SpawnCoin();
        }
    }

    void SpawnCoin()
    {
        float r = Random.value;
        GameObject prefabToSpawn = bronzeCoinPrefab;
        int defaultValue = 10;

        if (r < goldRate && goldCoinPrefab != null)
        {
            prefabToSpawn = goldCoinPrefab;
            defaultValue = 1000;
        }
        else if (r < goldRate + silverRate && silverCoinPrefab != null)
        {
            prefabToSpawn = silverCoinPrefab;
            defaultValue = 100;
        }

        if (prefabToSpawn == null) return;

        
        Vector2 randomXZ = Random.insideUnitCircle * spawnRadius;
        Vector3 spawnPos = new Vector3(
            spawnCenter.x + randomXZ.x,
            spawnHeightY,
            spawnCenter.z + randomXZ.y
        );

        GameObject coinObj = Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);
        CoinController ctrl = coinObj.GetComponent<CoinController>();
        if (ctrl != null)
        {
            ctrl.fallSpeed = coinSpeed;
            if (ctrl.value <= 0)
            {
                ctrl.value = defaultValue;
            }
        }
    }
}