using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    public float reach = 4f;
    public float speed = 0.7f;

    [SerializeField] private float stopDistance = 0.5f;
    [SerializeField] private GameObject attackObj;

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
        if (isAttackButton && canAttack) {
            AttackEnable();
        } else if (!canAttack) {
            float distance = Vector3.Distance(transform.position, attackPosition);
            float distaceRate = distance / reach;

            Vector3 attackDir = (attackPosition - transform.position).normalized;
            Vector3 movement = attackDir * speed * distaceRate;

            rb.linearVelocity = movement;

            if (distance < stopDistance) {
                AttackDisable();
            }

            // êiÇÒÇ≈ÇÈï˚å¸Ç…ï«Ç™Ç†ÇÈèÍçáÇÕçUåÇÇíÜé~Ç∑ÇÈ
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

                    AttackDisable();

                    break;
                }

                Debug.DrawRay(ray.origin, ray.direction * stopDistance, Color.red);
            }
        }
    }

    private void AttackEnable()
    {
        attackObj.SetActive(true);
        controller.canControll = false;
        canAttack = false;
        attackPosition = transform.position + new Vector3(controller.direction.x, 0.0f).normalized * reach;
        isAttackButton = false;

        // çUåÇíÜÇÕÉvÉåÉCÉÑÅ[Ç∆ìGÇÃìñÇΩÇËîªíËÇñ≥å¯Ç…Ç∑ÇÈ
        Physics.IgnoreLayerCollision(playerLayer, enemyLayer, true);
    }

    private void AttackDisable()
    {
        attackObj.SetActive(false);
        attackTime = 0.0f;
        canAttack = true;
        controller.canControll = true;

        // çUåÇÇ™èIÇÌÇ¡ÇΩÇÁÉvÉåÉCÉÑÅ[Ç∆ìGÇÃìñÇΩÇËîªíËÇóLå¯Ç…Ç∑ÇÈ
        Physics.IgnoreLayerCollision(playerLayer, enemyLayer, false);
    }

    //private void OnTriggerEnter(Collider other)
    //{
    //    if (other.tag == "Enemy") {
    //        Destroy(other.gameObject);
    //    }
    //}
}
