using UnityEngine;
using UnityEngine.InputSystem;


public class Player : MonoBehaviour
{
    public bool isAlive = true;    
    public float jumpForce = 10;
    Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
    }

    // Update is called once per frame
    void Update()
    {

        if(isAlive && !GameManager.Instance.GameOver)
        { 

            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                Debug.Log("Jump pressed");
                rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        //Debug.Log("Hit: " + collision.gameObject.name + " | tag: " + collision.gameObject.tag);
        if (collision.gameObject.CompareTag("Pipe"))
        {
            isAlive = false;
            // give it if when ressurection is available
            GameManager.Instance.GameOver = true;
            Debug.Log("Player died");
        }
    }
}
