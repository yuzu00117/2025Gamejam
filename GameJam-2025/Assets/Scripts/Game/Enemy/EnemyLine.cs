using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class EnemyLine : MonoBehaviour
{
    [SerializeField] private Transform startPoint;  // ラインの始点
    [SerializeField] private Transform endPoint;    // ラインの終点

    private LineRenderer lineRenderer;

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();

        lineRenderer.positionCount = 2; // 始点と終点
        lineRenderer.startWidth = 0.1f;
        lineRenderer.endWidth = 0.1f;

        // 線の色など（必要に応じて）
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = Color.red;
        lineRenderer.endColor = Color.red;
    }

    void Update()
    {
        if (startPoint && endPoint)
        {
            lineRenderer.SetPosition(0, startPoint.position);
            lineRenderer.SetPosition(1, endPoint.position);
        }
    }

    public Vector3 GetLineDirection()
    {
        return (endPoint.position - startPoint.position).normalized;
    }
}
