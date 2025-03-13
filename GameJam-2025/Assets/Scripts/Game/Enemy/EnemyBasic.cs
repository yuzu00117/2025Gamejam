using UnityEngine;

public class EnemyBasic : MonoBehaviour
{
    public EnemyStatus status;

    private float health;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = status.maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnDestroy()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Attack") {
            AddDamage(status.maxHealth);
        }
    }

    public void AddDamage(float damage)
    {
        health -= damage;

        if (health <= 0.0f) {
            Destroy(gameObject);
        }
    }
}
