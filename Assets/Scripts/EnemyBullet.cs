using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public float speed = 4f;

    void Start()
    {
        if (transform.position.x < 0) { speed = -speed; }

        Destroy(gameObject, 4f);  
    }

    void Update()
    {
        transform.position += Vector3.right * speed * Time.deltaTime;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerScript>().TakeDamage();
            Destroy(gameObject);
        }
        if (other.CompareTag("Player2"))
        {
            other.GetComponent<PlayerScript>().TakeDamage();
            Destroy(gameObject);
        }
        if (other.CompareTag("Shield"))
        {
            Destroy(gameObject);
        }
        if (other.CompareTag("Shield2"))
        {
            Destroy(gameObject);
        }
    }
}