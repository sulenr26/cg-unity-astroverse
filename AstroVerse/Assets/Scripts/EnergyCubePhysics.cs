using UnityEngine;
using UnityEngine.InputSystem;

public class EnergyCubePhysics : MonoBehaviour
{
    public float jumpForce = 5f;

    private Rigidbody rb;
    private bool jumpRequested;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            jumpRequested = true;
        }
    }

    void FixedUpdate()
    {
        if (jumpRequested)
        {
            rb.AddForce(Vector3.up * jumpForce,
                        ForceMode.Impulse);

            jumpRequested = false;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Energy Cube collided with: "
                  + collision.gameObject.name);
    }
}