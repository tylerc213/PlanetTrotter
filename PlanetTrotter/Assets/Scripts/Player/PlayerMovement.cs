using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{

    public float movespeed = 5f;

    private Rigidbody rb;
    private Vector3 movement;
    public Transform playerSprite;
    public float rotateSpeed = 720f;

    void Rotate()
    {
        Vector3 direction = new Vector3(movement.x, 0f, movement.z);

        if(direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            
            playerSprite.rotation = Quaternion.RotateTowards(playerSprite.rotation, targetRotation, rotateSpeed * Time.deltaTime);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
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

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector3(movement.x * movespeed, 0f, movement.z * movespeed);
    }
}

