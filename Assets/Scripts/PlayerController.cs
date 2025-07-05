using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public Vector3 up = new Vector3(0, 3f, 0);
    public Vector3 front = new Vector3(3f, 0, 0);
    Rigidbody rb;


    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }


    private void Update()
    {
        transform.Translate(transform.right * 2f * Time.deltaTime);
        var key = Keyboard.current;
            if (key.wKey.wasPressedThisFrame)
            {
                rb.AddForce(up);
            }
            if (key.sKey.wasPressedThisFrame)
            {
                rb.AddForce(-up);
            }
            if (key.dKey.wasPressedThisFrame)
            {
                rb.AddForce(front);
            }
            if (key.aKey.wasPressedThisFrame)
            {
                rb.AddForce(-front);
            }

        if (key.wKey.wasReleasedThisFrame || key.sKey.wasReleasedThisFrame) rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0, 0);
        if (key.dKey.wasReleasedThisFrame || key.aKey.wasReleasedThisFrame) rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
    }
}
