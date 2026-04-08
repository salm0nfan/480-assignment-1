using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour
{
 // Rigidbody of the player.
 private Rigidbody rb; 
 //counting score
 private int count;

 // Movement along X and Y axes.
 private float movementX;
 private float movementY;

 // Speed at which the player moves.
 public float speed = 0; 
 // text for score/winning
 public TextMeshProUGUI countText;
 public GameObject winTextObject;
// jump setup
public float jumpForces = 10.0f;
public bool canDoubleJump;

 // Start is called before the first frame update.
 void Start()
    {
 // Get and store the Rigidbody component attached to the player.
        rb = GetComponent<Rigidbody>();
        canDoubleJump = true;
// initialize count to 0 for pickups
        count = 0; 
        SetCountText();
        winTextObject.SetActive(false);
    }
 
 // This function is called when a move input is detected.
 void OnMove(InputValue movementValue)
    {
 // Convert the input value into a Vector2 for movement.
        Vector2 movementVector = movementValue.Get<Vector2>();

 // Store the X and Y components of the movement.
        movementX = movementVector.x; 
        movementY = movementVector.y; 
    }

bool isGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, 0.51f);
    }

void SetCountText() 
   {
       countText.text =  "Count: " + count.ToString();
       if (count >= 13)
       {
           winTextObject.SetActive(true);
           Destroy(GameObject.FindGameObjectWithTag("Enemy"));
       }
   }
 // FixedUpdate is called once per fixed frame-rate frame.
 void FixedUpdate() 
    {
 // Create a 3D movement vector using the X and Y inputs.
        Vector3 movement = new Vector3 (movementX, 0.0f, movementY);

 // Apply force to the Rigidbody to move the player.
        rb.AddForce(movement * speed); 

    }

void Update()
    {
        Vector3 jump = new Vector3(0f, jumpForces, 0f);
        //Debug.Log(jump);
        if(Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if(isGrounded())
            {
                rb.AddForce(jump);
                //Debug.Log("I GROUNDEDQ!!!");
                canDoubleJump = true;
            }
            else if(canDoubleJump)
            {
                rb.AddForce(jump);
                canDoubleJump = false;
            }
        }
    }

 void OnTriggerEnter(Collider other) 
    {
 // Check if the object the player collided with has the "PickUp" tag.
 if (other.gameObject.CompareTag("PickUp")) 
        {
 // Deactivate the collided object (making it disappear).
            other.gameObject.SetActive(false);
            count = count + 1;
            SetCountText();
        }
    }

private void OnCollisionEnter(Collision collision)
{
   if (collision.gameObject.CompareTag("Enemy"))
   {
       // Destroy the current object
       Destroy(gameObject); 
       // Update the winText to display "You Lose!"
       winTextObject.gameObject.SetActive(true);
       winTextObject.GetComponent<TextMeshProUGUI>().text = "You Lose!";
   }
}

}