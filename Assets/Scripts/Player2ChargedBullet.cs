using UnityEngine;

public class Player2ChargedBullet : MonoBehaviour
{
    public float speed = 10f;
    public float bulletHealth = 3f;

    void Start()
    {
        if (transform.position.x > 0) { speed = -speed; }
    }

    void Update()
    {
        transform.position += Vector3.right * speed * Time.deltaTime;

        if(bulletHealth <= 0)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            other.GetComponent<Enemy>().TakeDamage();
            --bulletHealth;
        }
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerScript>().TakeDamage();
            Destroy(gameObject);
        }

        if (other.CompareTag("BulletPower"))
        {
            other.GetComponent<BulletPowerUp>().P2TakeDamage();
            --bulletHealth;
        }
        if (other.CompareTag("ShieldPower"))
        {
            other.GetComponent<ShieldPowerUp>().P2TakeDamage();
            --bulletHealth;
        }
        if (other.CompareTag("HealPower"))
        {
            other.GetComponent<HealPowerUp>().P2TakeDamage();
            Destroy(gameObject);
        }

        if (other.CompareTag("Shield"))
        {
            Destroy(gameObject);
        }
    }
}