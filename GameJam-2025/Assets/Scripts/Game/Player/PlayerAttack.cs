using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    public float reach = 4f;
    public float speed = 0.7f;

    [SerializeField] private float stopDistance = 0.5f;

    private InputSystemActions inputActions;
    private PlayerController controller;
    private new Collider collider;
    private Rigidbody rb;
    private bool isAttackButton = false;
    private bool canAttack = true;
    private float attackTime = 0.0f;
    private Vector3 attackPosition = Vector3.zero;

    private int playerLayer;
    private int enemyLayer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inputActions = GetComponent<PlayerInputAction>().inputActions;
        controller = GetComponent<PlayerController>();
        rb = GetComponent<Rigidbody>();
        collider = GetComponent<Collider>();

        inputActions.Player.Attack.performed += (InputAction.CallbackContext context) => isAttackButton = true;

        playerLayer = LayerMask.NameToLayer("Player");
        enemyLayer = LayerMask.NameToLayer("Enemy");
    }

    // Update is called once per frame
    void Update()
    {
        // isAttackButton = inputActions.Player.Attack.IsPressed();
    }

    private void FixedUpdate()
    {
        Debug.Log(controller.direction);
        Debug.Log(isAttackButton);

        if (isAttackButton && canAttack) {
            Debug.Log("UŒ‚ŠJn: canAttack = false ‚É‚·‚é");

            controller.canControll = false;
            canAttack = false;
            attackPosition  = transform.position + new Vector3(controller.direction.x, 0.0f).normalized * reach;

            // UŒ‚’†‚ÍƒvƒŒƒCƒ„[‚Æ“G‚Ì“–‚½‚è”»’è‚ğ–³Œø‚É‚·‚é
            Physics.IgnoreLayerCollision(playerLayer, enemyLayer, true);

            isAttackButton = false;

        } else if (!canAttack) {
            Debug.Log("UŒ‚’†");

            float distance = Vector3.Distance(transform.position, attackPosition);
            float distaceRate = distance / reach;

            Vector3 attackDir = (attackPosition - transform.position).normalized;
            Vector3 movement = attackDir * speed * distaceRate;

            rb.linearVelocity = movement;

            if (distance < stopDistance) {
                Debug.Log("UŒ‚I—¹: canAttack = true ‚É‚·‚é");

                attackTime = 0.0f;
                canAttack = true;
                controller.canControll = true;

                // UŒ‚‚ªI‚í‚Á‚½‚çƒvƒŒƒCƒ„[‚Æ“G‚Ì“–‚½‚è”»’è‚ğ—LŒø‚É‚·‚é
                Physics.IgnoreLayerCollision(playerLayer, enemyLayer, false);
            }

            // i‚ñ‚Å‚é•ûŒü‚É•Ç‚ª‚ ‚éê‡‚ÍUŒ‚‚ğ’†~‚·‚é
            const int rayCount = 8;

            for (int i = 0; i < rayCount; i++) {
                Vector3 rayPos;
                
                if(controller.direction.x > 0.0f) {
                    rayPos = collider.bounds.max;
                } else {
                    rayPos = collider.bounds.min;
                }

                rayPos.y = collider.bounds.min.y + collider.bounds.size.y / rayCount * i;
                rayPos.z = 0.0f;

                Ray ray = new Ray(rayPos, new Vector3(controller.direction.x, 0.0f, 0.0f));
                RaycastHit hit;

                if (Physics.Raycast(ray, out hit, stopDistance)) {
                    if (hit.collider.tag == "Enemy") continue;

                    attackTime = 0.0f;
                    canAttack = true;
                    controller.canControll = true;
                    // UŒ‚‚ªI‚í‚Á‚½‚çƒvƒŒƒCƒ„[‚Æ“G‚Ì“–‚½‚è”»’è‚ğ—LŒø‚É‚·‚é
                    Physics.IgnoreLayerCollision(playerLayer, enemyLayer, false);

                    Debug.Log("Hit");

                    break;
                }

                Debug.DrawRay(ray.origin, ray.direction * stopDistance, Color.red);
            }
        }
    }
}
