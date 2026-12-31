using UnityEngine;
using UnityEngine.SceneManagement;

public class AutoJump : MonoBehaviour
{
    public Rigidbody2D rb;
    public float jumpForce = 10f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.contacts[0].normal.y > 0.5f)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpForce
                );
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       
    }
    void OnBecameInvisible()
    {
        Debug.Log("Player left cam's view");
        SceneManager.LoadScene(2);
    }

    void Die()
    {
        Destroy(gameObject);
    }
}
