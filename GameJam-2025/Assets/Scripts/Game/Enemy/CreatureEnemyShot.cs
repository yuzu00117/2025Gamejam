using UnityEngine;

public class CreatureEnemyShot : MonoBehaviour
{
    [SerializeField] GameObject ball;
    private float ballSpeed = 10.0f;
    private float time = 3.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Playerのタグが付いたオブジェクトを探す
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        // LookAt関数を使ってプレイヤーの方向を向く
        transform.LookAt(player.transform);
        // 時間を減らす
        time -= Time.deltaTime;
        // 時間が0以下になったら弾を撃つ
        if(time <= 0)
        {
            BulletShot();
            time = 3.0f;
        }
    }

    // 弾を撃つ
    void BulletShot()
    {
        GameObject shotObj = Instantiate(ball, transform.position, Quaternion.identity);
        shotObj.GetComponent<Rigidbody>().linearVelocity = transform.forward * ballSpeed;
    }
}
