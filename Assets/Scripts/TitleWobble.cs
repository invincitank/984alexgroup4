using UnityEngine;
using System.Collections;

public class TitleWobble : MonoBehaviour
{

    public float height = 0.5f;
    public float speed = 2.0f;

    private Vector3 startPosition;

    private void Start(){
        startPosition = transform.position;
    }

    void Update(){
        float newY = startPosition.y + Mathf.Sin(Time.time * speed) * height;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }
}
