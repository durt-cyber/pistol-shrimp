using UnityEngine;

public class gun : MonoBehaviour
{
    Rigidbody2D rb;
    public float recoil = 100;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // Apply recoil in the opposite direction the gun is pointing
            Vector2 recoilDirection = -(Vector2)transform.right;
            rb.AddForce(recoilDirection * recoil, ForceMode2D.Force);
        }
    }
}