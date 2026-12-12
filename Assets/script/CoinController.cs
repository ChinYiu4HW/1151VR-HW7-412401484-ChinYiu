using UnityEngine;

public class CoinController : MonoBehaviour
{
    public int value = 100;          // 金幣 1000 銀幣 100 銅幣 10
    public float fallSpeed = 5.0f;   // 掉落速度
    public float destroyY = -2.0f;   // 低於這個高度時會自動 Destroy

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
        
        transform.position += Vector3.down * (fallSpeed * Time.deltaTime);

        // 掉出這範圍自動銷毀
        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // 檢查是否碰到 Player
        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null)
        {
            player = other.GetComponentInParent<PlayerController>();
        }

        if (player != null)
        {
            player.PlayCatchJumpAnimation();

            if (director != null)
            {
                director.AddMoney(value);
            }

            Destroy(gameObject);
        }
    }
}