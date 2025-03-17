using UnityEngine;

public class CreatureEnemyShot : MonoBehaviour
{
    [SerializeField] GameObject player;
    [SerializeField] GameObject ball;
    private float ballSpeed = 10.0f;
    private float time = 1.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.LookAt(player.transform);
        time -= Time.deltaTime;
        if(time <= 0)
        {
            BulletShot();
            time = 1.0f;
        }
    }

    // ???????????
    void BulletShot()
    {
        GameObject shotObj = Instantiate(ball, transform.position, Quaternion.identity);
        shotObj.GetComponent<Rigidbody>().linearVelocity = transform.forward * ballSpeed;
    }
}
