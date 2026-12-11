using UnityEngine;

public class Player2Bullet : MonoBehaviour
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
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerScript>().TakeDamage();
            Destroy(gameObject);
        }

        if (other.CompareTag("BulletPower"))
        {
            other.GetComponent<BulletPowerUp>().P2TakeDamage();
            Destroy(gameObject);
        }
        if (other.CompareTag("ShieldPower"))
        {
            other.GetComponent<ShieldPowerUp>().P2TakeDamage();
            Destroy(gameObject);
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