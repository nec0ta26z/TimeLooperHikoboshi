using UnityEngine;

public class Body_controller : MonoBehaviour
{
    public int id;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            body.instance.DeactivateDeadBody(this.id);
            Destroy(this.gameObject);
        }
    }
}
