using Unity.VisualScripting;
using UnityEngine;

public class BulletSound : MonoBehaviour
{
    AudioSource bullet;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bullet = gameObject.GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void OnDestroy()
    {
        bullet.Play();
    }
}
