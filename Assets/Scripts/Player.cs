using UnityEngine;
using UnityEngine.InputSystem;


public class Player : MonoBehaviour
{   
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

        if(GameManager.Instance.CurrentState == GameState.Playing)
        { 
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                Debug.Log("Jump pressed");
                rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
            }
            if(Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                GameManager.Instance.TogglePause();
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        //Debug.Log("Hit: " + collision.gameObject.name + " | tag: " + collision.gameObject.tag);
        if (collision.gameObject.CompareTag("Pipe"))
        {
            GameManager.Instance.SetState(GameState.GameOver);
            Debug.Log("Player died");
        }
    }
}
