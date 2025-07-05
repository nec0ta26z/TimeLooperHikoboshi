using UnityEngine;

public class CameraMove : MonoBehaviour
{

    public Vector3 moveSpeed;
    private Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.AddForce(moveSpeed);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
