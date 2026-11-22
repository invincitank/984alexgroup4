using UnityEngine;

public class PlayerBullet : MonoBehaviour
{
    public float speed = 8f;

    void Start()
    {
        if (transform.position.x > 0) { speed = -speed; }

        Destroy(gameObject, 1.05f);   // middle of screen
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
    }
}