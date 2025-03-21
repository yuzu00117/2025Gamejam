using UnityEngine;

public class CreatureBullet : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    // ‚È‚É‚©‚É‚Ô‚Â‚©‚Á‚½‚çÁ‚·
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player")) // ƒvƒŒƒCƒ„[‚É‚ ‚½‚Á‚½‚ç
        {
            Destroy(gameObject); // ’e‚ğÁ‚·
        }
    }
}
