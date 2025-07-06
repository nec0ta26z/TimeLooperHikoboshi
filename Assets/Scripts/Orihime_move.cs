using UnityEngine;

public class Orihime_move : MonoBehaviour
{
    bool move = false;
    bool isMoved = false;
    public float moveSpeed;
    Rigidbody rb;
    public int HP;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("wall_r"))
        {
            move = true;
        }
        else if (other.CompareTag("wall_l"))
        {
            move = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player_Bullet"))
        {
            HP--;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!isMoved)
        {
            if (move)
            {
                rb.AddForce(new Vector3(moveSpeed, 0, 0));
                isMoved = true;
            }
        }

        if (HP <= 0)
        {
            Destroy(this.gameObject);
        }
    }
}
