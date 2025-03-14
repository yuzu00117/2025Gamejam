using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float delay = 6.0f;
    [SerializeField] private Vector3 offset = new Vector3(-3, 2, -10);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.position = new Vector3(player.position.x, player.position.y, 0.0f) + offset;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector3 pos = new Vector3(player.position.x, player.position.y, 0.0f) + offset;
        transform.position = Vector3.Lerp(transform.position, pos, delay * Time.deltaTime);
    }
}
