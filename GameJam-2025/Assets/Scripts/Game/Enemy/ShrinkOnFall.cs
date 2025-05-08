using UnityEngine;

public class ShrinkOnFall : MonoBehaviour
{
    [SerializeField] private float shrinkDuration = 0.5f; // 縮む時間

    private Rigidbody rb = null;
    private Transform parent = null;

    private float shrinkTime = 0.0f;
    private float waitTime = 0.0f;
    private const float velocityThreshold = 0.1f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        waitTime += Time.deltaTime;

        if (parent != null) {
            shrinkTime += Time.deltaTime;
            Vector3 scale = Vector3.Lerp(Vector3.one, Vector3.zero, Easing.EaseInQuad(shrinkTime / shrinkDuration));
            parent.localScale = scale;

            if (shrinkTime >= shrinkDuration) {
                Destroy(parent.gameObject);
            }

        } else if (rb.linearVelocity.sqrMagnitude < velocityThreshold * velocityThreshold &&
                   rb.angularVelocity.sqrMagnitude < velocityThreshold * velocityThreshold &&
                   waitTime > shrinkDuration) {
            // 親オブジェクトを地面に生成
            Ray ray = new Ray(transform.position, Vector3.down);
            Vector3 hitPos = Vector3.zero;
            RaycastHit hit;

            bool isHit = Physics.Raycast(ray, out hit, 100.0f);

            if (isHit) {
                Debug.Log("Hit Position: " + hit.point);
                Debug.Log(hit.transform.name);
                hitPos = hit.point;
            } else {
                return;
            }

            // 空の親オブジェクトを生成
            parent = new GameObject("ShrinkOrigin").transform;
            parent.transform.position = hitPos;

            transform.SetParent(parent, true);

            Destroy(GetComponent<Collider>());
            Destroy(rb);
        }
    }
}
