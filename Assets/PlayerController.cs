using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public Transform cameraTransform;
    public float rotationSpeed = 100f;

    void Update()
    {
        // WASD Movement
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;

        camForward.y = 0f;
        camRight.y = 0f;

        camForward.Normalize();
        camRight.Normalize();

        Vector3 moveDirection = (camForward * vertical + camRight * horizontal).normalized;

        transform.position += moveDirection * moveSpeed * Time.deltaTime;

        // jump on space bar
        if (Input.GetKeyDown(KeyCode.Space))
        {
            transform.position += Vector3.up * 1f; // Simple jump, can be improved with Rigidbody and physics
        }

        // if input Q reset rotation to 0 0 0
        if (Input.GetKeyDown(KeyCode.Q))
        {
            transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        }
    }
}