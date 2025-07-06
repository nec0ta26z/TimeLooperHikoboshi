using UnityEngine;

public class Body_controller : MonoBehaviour
{
    public int id;

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            body.instance.DeactivateDeadBody(this.id);
            Destroy(this.gameObject);
        }
    }
}
