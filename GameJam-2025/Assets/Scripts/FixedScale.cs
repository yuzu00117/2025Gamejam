using UnityEngine;

public class FixedScale : MonoBehaviour
{
    private Vector3 firstScale;
    private Transform parentTransform;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        firstScale = transform.localScale;
        parentTransform = transform.parent;
    }

    // Update is called once per frame
    void Update()
    {
        if (parentTransform != null) {
            // 親のスケールに合わせて自身のスケールを調整
            transform.localScale = new Vector3(
                firstScale.x / parentTransform.localScale.x,
                firstScale.y / parentTransform.localScale.y,
                firstScale.z / parentTransform.localScale.z
            );
        } else {
            // 親がいない場合は元のスケールを維持
            transform.localScale = firstScale;
        }
    }
}
