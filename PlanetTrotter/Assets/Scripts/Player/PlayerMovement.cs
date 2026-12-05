using UnityEngine;
using UnityEngine.InputSystem;

// Automatically adds a rigidbody
[RequireComponent(typeof(Rigidbody))]

public class PlayerMovement : MonoBehaviour
{

    // Horizontal move speed
    public float movespeed = 5f;

    // Used for movement
    private Rigidbody rb;
    private Vector3 movement;

    // Levi-Defined
    public Transform playerSprite;
    public float rotateSpeed = 720f;

    // Levi-Implemented
    void Rotate()
    {
        Vector3 direction = new Vector3(movement.x, 0f, movement.z);

        if(direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            
            playerSprite.rotation = Quaternion.RotateTowards(playerSprite.rotation, targetRotation, rotateSpeed * Time.deltaTime);
        }
    }

    // Initialize rb
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    // Set movement.x and movement.z based on input presses per frame
    // Basically, get normalized direction
    void Update()
    {
        movement = Vector3.zero;

        if (Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
        {
            movement.z += 1f;
        }

        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
        {
            movement.z -= 1f;
        }

        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
        {
            movement.x += 1f;
        }

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
        {
            movement.x -= 1f;
        }

        movement = movement.normalized;

        Rotate();
    }

    // Adjust the player's linear velocity regularly based on key inputs and movement speed
    void FixedUpdate()
    {
        rb.linearVelocity = new Vector3(movement.x * movespeed, 0f, movement.z * movespeed);
    }
}

