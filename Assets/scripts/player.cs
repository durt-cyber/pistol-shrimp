using UnityEngine;

public class player : MonoBehaviour
{
    public float speed = 1.0f;
    Rigidbody2D rb;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        float move = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2 (move * speed, rb.linearVelocityY);
    }
}
