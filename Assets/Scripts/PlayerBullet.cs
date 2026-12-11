using UnityEngine;

public class PlayerBullet : MonoBehaviour
{
    AudioSource bullet;
    public float speed = 8f;

    void Start()
    {
        bullet = gameObject.GetComponent<AudioSource>();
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
            bullet.Play();
            Destroy(gameObject);
        }
        if (other.CompareTag("Player2"))
        {
            other.GetComponent<PlayerScript>().TakeDamage();
            bullet.Play();
            Destroy(gameObject);
        }

        if (other.CompareTag("BulletPower"))
        {
            other.GetComponent<BulletPowerUp>().P1TakeDamage();
            bullet.Play();
            Destroy(gameObject);
        }
        if (other.CompareTag("ShieldPower"))
        {
            other.GetComponent<ShieldPowerUp>().P1TakeDamage();
            bullet.Play();
            Destroy(gameObject);
        }

        if (other.CompareTag("HealPower"))
        {
            other.GetComponent<HealPowerUp>().P1TakeDamage();
            bullet.Play();
            Destroy(gameObject);
        }


        if (other.CompareTag("Shield2"))
        {
            bullet.Play();
            Destroy(gameObject);
        }
    }
}