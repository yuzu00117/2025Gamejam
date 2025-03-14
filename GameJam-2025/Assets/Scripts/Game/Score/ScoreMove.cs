using System.Runtime.CompilerServices;
using UnityEngine;

public class ScoreMove : MonoBehaviour
{
    [SerializeField] private float speed = 0.7f;
    [SerializeField] private float firstSpeed = 3.0f;
    [SerializeField] private GameObject target;

    private float score = 0.0f;
    private Rigidbody rb;

    private bool isFirst = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        // 最初にランダムな方向に力を加える
        if (isFirst) {
            Vector3 randomDirection = new Vector3(Random.Range(-1.0f, 1.0f), 0, Random.Range(-1.0f, 1.0f));
            rb.AddForce(randomDirection.normalized * firstSpeed, ForceMode.VelocityChange);

            isFirst = false;
        }

        Vector3 toTatget = target.transform.position - transform.position;
        Vector3 movement = toTatget.normalized * speed;

        // 距離が近い場合はスピードを落とす
        if (toTatget.magnitude < 1.0f) {
            movement = toTatget.normalized * 0.1f;
        }

        rb.AddForce(movement, ForceMode.VelocityChange);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player") {
            Destroy(gameObject);
        }
    }
}
