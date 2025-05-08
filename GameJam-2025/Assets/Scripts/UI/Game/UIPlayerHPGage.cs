using System.Runtime.CompilerServices;
using UnityEngine;

public class UIPlayerHPGage : MonoBehaviour
{
    [SerializeField] private GameObject player;

    private PlayerStatus status;
    private RectTransform rectTransform;
    private Vector3 firstScale;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        status = player.GetComponent<PlayerStatus>();
        rectTransform = GetComponent<RectTransform>();

        firstScale = transform.localScale;
    }

    // Update is called once per frame
    void Update()
    {
        rectTransform.localScale = new Vector3(status.GetHealth() / status.maxHealth * firstScale.x, firstScale.y, firstScale.z);
    }
}
