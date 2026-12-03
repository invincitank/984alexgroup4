using UnityEngine;
using UnityEngine.UIElements;
public class Ball : MonoBehaviour
{
    public PlayerScript leftPlayer;
    public PlayerScript rightPlayer;
    public float startingSpeed = 6f;
    Rigidbody2D rb;
    float speed;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Launch();
    }
    void Update()
    {
        Vector2 v = rb.linearVelocity;
        float y = transform.position.y;

        if ((y > 3.6f && v.y > 0) || (y < -4.8f && v.y < 0))
        {
            rb.linearVelocity = new Vector2(v.x, -v.y); // more values because i love math (totally)
        }
        if (transform.position.x < -9f)
        {
            if (leftPlayer != null) { leftPlayer.TakeDamage(); }
            Respawn();
        }
        if (transform.position.x > 9f)
        {
            if (rightPlayer != null) { rightPlayer.TakeDamage(); }
            Respawn();
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            float x = 1;
            if (rb.linearVelocity.x > 0) { x = -1; }
            float hitOffset = (transform.position.y - other.transform.position.y) / other.bounds.extents.y;
            speed = speed * 1.05f;     
            rb.linearVelocity = new Vector2(x, hitOffset).normalized * speed;
        }
        if (other.CompareTag("Player2"))
        {
            float x = 1;
            if (rb.linearVelocity.x > 0) { x = -1; }
            float hitOffset = (transform.position.y - other.transform.position.y) / other.bounds.extents.y;
            speed = speed * 1.05f;     
            rb.linearVelocity = new Vector2(x, hitOffset).normalized * speed;
        }
        if (other.CompareTag("Shield"))
        {
            float x = 1;
            if (rb.linearVelocity.x > 0) { x = -1; }
            float hitOffset = (transform.position.y - other.transform.position.y) / other.bounds.extents.y;
            speed = speed * 1.05f;     
            rb.linearVelocity = new Vector2(x, hitOffset).normalized * speed;
        }
        if (other.CompareTag("Shield2"))
        {
            float x = 1;
            if (rb.linearVelocity.x > 0) { x = -1; }
            float hitOffset = (transform.position.y - other.transform.position.y) / other.bounds.extents.y;
            speed = speed * 1.05f;     
            rb.linearVelocity = new Vector2(x, hitOffset).normalized * speed;
        }
    }
    void Respawn()
    {
        rb.linearVelocity = Vector2.zero;
        transform.position = new Vector3(0, 20, 0);   
        Invoke("Launch", 3f);                         
    }
    void Launch()
    {
        speed = startingSpeed;
        transform.position = Vector3.zero;
        float x = Random.Range(0, 2) == 0 ? -1 : 1;     
        float y = Random.Range(-1f, 1f);                
        rb.linearVelocity = new Vector2(x, y).normalized * speed;
    }
}