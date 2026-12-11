using UnityEngine;

public class PlayerBullet : MonoBehaviour
{
    public float speed = 8f;

    void Start()
    {
        if (transform.position.x > 0) { speed = -speed; }
    }

    void Update()
    {
        transform.position += Vector3.right * speed * Time.deltaTime;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            other.GetComponent<Enemy>().TakeDamage();
            Destroy(gameObject);
        }
        if (other.CompareTag("Player2"))
        {
            other.GetComponent<PlayerScript>().TakeDamage();
            Destroy(gameObject);
        }

        if (other.CompareTag("BulletPower"))
        {
            other.GetComponent<BulletPowerUp>().P1TakeDamage();
            Destroy(gameObject);
        }
        if (other.CompareTag("ShieldPower"))
        {
            other.GetComponent<ShieldPowerUp>().P1TakeDamage();
            Destroy(gameObject);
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