using UnityEngine;

public class PlayerCollisionMove : MonoBehaviour
{
    private new SphereCollider collider;
    private PlayerController controller;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controller = transform.parent.GetComponent<PlayerController>();
        collider = GetComponent<SphereCollider>();
    }

    private void FixedUpdate()
    {
        // プレイヤーの移動方向に合わせてコライダーを移動させる
        collider.center = new Vector3(-controller.direction.x, 0.0f, controller.direction.y) * collider.radius;
    }
}
