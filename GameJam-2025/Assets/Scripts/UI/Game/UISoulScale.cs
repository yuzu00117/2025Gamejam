using UnityEngine;

public class UISoulScale : MonoBehaviour
{
    [SerializeField] private float scaleSpeed = 1.0f; // Scale speed
    private Vector3 firstScale;
    private PlayerStatus playerStatus;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerStatus = GamePlayManager.instance.GetPlayer().GetComponent<PlayerStatus>();
        firstScale = transform.localScale;
    }

    // Update is called once per frame
    void Update()
    {
        // 
    }
}
