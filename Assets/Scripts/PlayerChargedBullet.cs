using UnityEngine;

public class PlayerChargedBullet : MonoBehaviour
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
        if (other.CompareTag("Player2"))
        {
            other.GetComponent<PlayerScript>().TakeDamage();
            Destroy(gameObject);
        }

        if (other.CompareTag("BulletPower"))
        {
            other.GetComponent<BulletPowerUp>().P1TakeDamage();
            --bulletHealth;
        }
        if (other.CompareTag("ShieldPower"))
        {
            other.GetComponent<ShieldPowerUp>().P1TakeDamage();
            --bulletHealth;
        }
        if (other.CompareTag("HealPower"))
        {
            other.GetComponent<HealPowerUp>().P1TakeDamage();
            Destroy(gameObject);
        }

        if (other.CompareTag("Shield2"))
        {
            Destroy(gameObject);
        }
    }
}