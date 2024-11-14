using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    // Rigidbody of the player.
    private Rigidbody rb;

    // Movement along X and Z axes (not Y as we're moving in 2D space for the floor).
    private float movementX;
    private float movementZ;

    // Speed at which the player moves.
    public float speed = 5f;

    // Start is called before the first frame update.
    void Start()
    {
        // Get and store the Rigidbody component attached to the player.
        rb = GetComponent<Rigidbody>();

        // Optional: Set Rigidbody to interpolate to smooth out movement (optional, good for fast inputs)
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    // This function is called when a move input is detected.
    void OnMove(InputValue movementValue)
    {
        // Convert the input value into a Vector2 for movement.
        Vector2 movementVector = movementValue.Get<Vector2>();

        // Store the X and Z components of the movement. We use Z instead of Y for proper floor movement.
        movementX = movementVector.x;
        movementZ = movementVector.y;
    }

    // FixedUpdate is called once per fixed frame-rate frame.
    private void FixedUpdate() 
    {
        // Create a 3D movement vector using the X and Z inputs (ignore Y as it’s not needed for ground movement).
        Vector3 movement = new Vector3(movementX, 0f, movementZ);

        // If the speed is greater than zero, apply the force. This controls movement.
        if (movement.magnitude > 0.1f)
        {
            // Apply force directly to the Rigidbody for smooth movement.
            rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
        }
    }
}