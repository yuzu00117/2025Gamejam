using UnityEngine;

public class UITo3DPos : MonoBehaviour
{
    [SerializeField] private Transform target;
    private RectTransform rectTransform;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    // Update is called once per frame
    void Update()
    {
        rectTransform.position = Camera.main.WorldToScreenPoint(target.position);
    }
}
