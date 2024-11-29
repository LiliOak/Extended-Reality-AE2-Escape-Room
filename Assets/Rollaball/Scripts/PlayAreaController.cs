using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Inputs;

// Add a new public InputActionReference variable for joystick input.
public class PlayAreaController : MonoBehaviour
{
    public float rotationSpeed = 100f;
    public float maxRotationAngle = 10f;

    // Reference to the XR Input Action.
    public InputActionReference rotateInputAction;

    // Rotation values.
    private float rotationX;
    private float rotationY;

    void Start()
    {
        // Enable the input action for joystick.
        if (rotateInputAction != null)
        {
            rotateInputAction.action.Enable();
        }
    }

    // FixedUpdate is called on a fixed time step, perfect for physics calculations.
    void FixedUpdate()
    {
        // If rotateInputAction is assigned, get its value.
        if (rotateInputAction != null)
        {
            Vector2 joystickInput = rotateInputAction.action.ReadValue<Vector2>();

            // Use joystick input to control the rotation.
            rotationX = joystickInput.y;
            rotationY = -joystickInput.x; // Invert for intuitive controls.
        }

        // Calculate the new rotation based on joystick input.
        Vector3 rotation = new Vector3(rotationX, 0.0f, rotationY) * rotationSpeed * Time.fixedDeltaTime;

        // Apply rotation to the play area.
        transform.Rotate(rotation, Space.World);

        // Limit the rotation angles to ±10 degrees.
        ClampRotation();
    }

    // Clamp the rotation to within the defined angle limits.
    private void ClampRotation()
    {
        Vector3 currentRotation = transform.eulerAngles;

        if (currentRotation.x > 180) currentRotation.x -= 360;
        if (currentRotation.z > 180) currentRotation.z -= 360;

        currentRotation.x = Mathf.Clamp(currentRotation.x, -maxRotationAngle, maxRotationAngle);
        currentRotation.z = Mathf.Clamp(currentRotation.z, -maxRotationAngle, maxRotationAngle);

        transform.eulerAngles = new Vector3(currentRotation.x, 0.0f, currentRotation.z);
    }
}
